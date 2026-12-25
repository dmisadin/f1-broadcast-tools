import { Component, computed, effect, HostListener, inject, input, signal, untracked } from '@angular/core';
import { WidgetPlacement } from '../overlay-layout.model';
import { OverlayLayoutService } from '../overlay-layout.service';
import { WidgetHostComponent } from '../widget-host/widget-host.component';

const wheelStepThreshold = 50;
const pendingPositionTimeoutMs = 1000;

interface DragState {
    key: string;
    pointerId: number;
    pointerX: number;
    pointerY: number;
    startX: number;
    startY: number;
    x: number;
    y: number;
}

interface Position {
    x: number;
    y: number;
}

interface PositionedWidget extends WidgetPlacement {
    dragging: boolean;
}

@Component({
    selector: 'desktop-overlay',
    imports: [WidgetHostComponent],
    templateUrl: './desktop-overlay.component.html',
    styleUrl: './desktop-overlay.component.css',
})
export class DesktopOverlayComponent {
    private readonly layoutService = inject(OverlayLayoutService);

    editable = input<string>();

    private readonly viewport = signal({ width: window.innerWidth, height: window.innerHeight });
    private readonly drag = signal<DragState | null>(null);
    private readonly pending = signal<ReadonlyMap<string, Position>>(new Map());
    private queuedMove: (Position & { key: string }) | null = null;
    private moveInFlight = false;
    private wheelDelta = 0;

    protected readonly layout = this.layoutService.layout;
    protected readonly isEditing = computed(() => this.editable() === 'true' && this.layout()?.isEditing === true);

    protected readonly stage = computed(() => {
        const layout = this.layout();
        if (!layout)
            return { scale: 1, transform: '' };

        const { width, height } = this.viewport();
        const scale = Math.min(width / layout.stageWidth, height / layout.stageHeight);
        const offsetX = (width - layout.stageWidth * scale) / 2;
        const offsetY = (height - layout.stageHeight * scale) / 2;
        return { scale, transform: `translate(${offsetX}px, ${offsetY}px) scale(${scale})` };
    });

    protected readonly widgets = computed<PositionedWidget[]>(() => {
        const layout = this.layout();
        if (!layout)
            return [];

        const drag = this.drag();
        const pending = this.pending();
        return layout.widgets
            .filter(widget => widget.isVisible)
            .map(widget => {
                if (drag?.key === widget.key)
                    return { ...widget, x: drag.x, y: drag.y, dragging: true };

                const position = pending.get(widget.key);
                return { ...widget, ...position, dragging: false };
            });
    });

    constructor() {
        effect(() => {
            const layout = this.layout();
            const pending = untracked(this.pending);
            if (!layout || pending.size === 0)
                return;

            const confirmed = [...pending].filter(([key, position]) => {
                const widget = layout.widgets.find(candidate => candidate.key === key);
                return !widget || (widget.x === position.x && widget.y === position.y);
            });

            if (confirmed.length > 0)
                this.pending.set(new Map([...pending].filter(([key]) => !confirmed.some(([done]) => done === key))));
        });

        effect(() => {
            if (!this.isEditing())
                untracked(() => this.drag.set(null));
        });
    }

    @HostListener('window:resize')
    protected onResize(): void {
        this.viewport.set({ width: window.innerWidth, height: window.innerHeight });
    }

    @HostListener('window:keydown', ['$event'])
    protected onKeyDown(event: KeyboardEvent): void {
        if (this.isEditing() && (event.key === 'Escape' || event.key === 'Enter'))
            this.finishEditing();
    }

    protected onPointerDown(event: PointerEvent, widget: WidgetPlacement): void {
        if (!this.isEditing() || event.button !== 0)
            return;

        event.preventDefault();
        (event.currentTarget as HTMLElement).setPointerCapture(event.pointerId);
        this.drag.set({
            key: widget.key,
            pointerId: event.pointerId,
            pointerX: event.clientX,
            pointerY: event.clientY,
            startX: widget.x,
            startY: widget.y,
            x: widget.x,
            y: widget.y,
        });
    }

    protected onPointerMove(event: PointerEvent): void {
        const drag = this.drag();
        const layout = this.layout();
        if (!drag || !layout || drag.pointerId !== event.pointerId)
            return;

        const widget = layout.widgets.find(candidate => candidate.key === drag.key);
        if (!widget)
            return;

        const scale = this.stage().scale;
        const x = clamp(Math.round(drag.startX + (event.clientX - drag.pointerX) / scale), layout.stageWidth - widget.width);
        const y = clamp(Math.round(drag.startY + (event.clientY - drag.pointerY) / scale), layout.stageHeight - widget.height);
        if (x === drag.x && y === drag.y)
            return;

        this.drag.set({ ...drag, x, y });
        this.queueMove({ key: drag.key, x, y });
    }

    protected onPointerUp(event: PointerEvent): void {
        const drag = this.drag();
        if (!drag || drag.pointerId !== event.pointerId)
            return;

        this.drag.set(null);
        if (drag.x === drag.startX && drag.y === drag.startY)
            return;

        const position: Position = { x: drag.x, y: drag.y };
        this.pending.update(pending => new Map(pending).set(drag.key, position));
        setTimeout(() => this.clearPending(drag.key, position), pendingPositionTimeoutMs);
    }

    protected onWheel(event: WheelEvent, widget: WidgetPlacement): void {
        if (!this.isEditing())
            return;

        event.preventDefault();
        if (Math.sign(event.deltaY) !== Math.sign(this.wheelDelta))
            this.wheelDelta = 0;

        this.wheelDelta += event.deltaY;
        if (Math.abs(this.wheelDelta) < wheelStepThreshold)
            return;

        const direction = Math.sign(this.wheelDelta);
        this.wheelDelta = 0;
        const step = this.layout()?.scaleStep ?? 5;
        void this.layoutService.setScale(widget.key, widget.scale - direction * step);
    }

    protected finishEditing(): void {
        this.drag.set(null);
        void this.layoutService.setEditing(false);
    }

    private queueMove(move: Position & { key: string }): void {
        this.queuedMove = move;
        if (!this.moveInFlight)
            void this.flushMoves();
    }

    private async flushMoves(): Promise<void> {
        this.moveInFlight = true;
        while (this.queuedMove) {
            const move = this.queuedMove;
            this.queuedMove = null;
            await this.layoutService.moveTo(move.key, move.x, move.y);
        }
        this.moveInFlight = false;
    }

    private clearPending(key: string, position: Position): void {
        if (this.pending().get(key) !== position)
            return;

        this.pending.update(pending => {
            const next = new Map(pending);
            next.delete(key);
            return next;
        });
    }
}

function clamp(value: number, max: number): number {
    return Math.min(Math.max(value, 0), Math.max(0, max));
}
