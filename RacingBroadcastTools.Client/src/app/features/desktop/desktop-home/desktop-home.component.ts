import { Component, computed, inject, OnDestroy, OnInit, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { DesktopStatusService, TelemetryStatus } from '../desktop-status.service';
import { WidgetPlacement } from '../overlay-layout.model';
import { OverlayLayoutService } from '../overlay-layout.service';
import { WidgetHostComponent } from '../widget-host/widget-host.component';

const statusPollMs = 2000;
const previewMaxWidth = 766;
const previewMaxHeight = 540;

interface ObsSource {
    name: string;
    url: string;
    size: string;
}

interface CopyFeedback {
    url: string;
    succeeded: boolean;
}

@Component({
    selector: 'desktop-home',
    imports: [WidgetHostComponent],
    templateUrl: './desktop-home.component.html',
    styleUrl: './desktop-home.component.css',
})
export class DesktopHomeComponent implements OnInit, OnDestroy {
    private readonly layoutService = inject(OverlayLayoutService);
    private readonly statusService = inject(DesktopStatusService);
    private readonly shell = inject(ActivatedRoute).snapshot.queryParamMap.get('shell');
    private pollTimer: ReturnType<typeof setInterval> | undefined;

    protected readonly subtitle = this.shell ? `${this.shell} + Angular proof of concept` : 'Angular proof of concept';
    protected readonly layout = this.layoutService.layout;
    protected readonly widgets = computed(() => this.layout()?.widgets ?? []);
    protected readonly telemetry = signal<TelemetryStatus | null>(null);
    protected readonly backendReachable = signal(true);
    protected readonly retryFailed = signal(false);
    protected readonly demoData = signal(true);
    protected readonly previewKey = signal<string | null>(null);
    protected readonly copyFeedback = signal<CopyFeedback | null>(null);

    protected readonly status = computed(() => {
        const telemetry = this.telemetry();
        if (!this.backendReachable())
            return { text: 'Backend not reachable', css: 'error' };

        switch (telemetry?.state) {
            case 'Receiving': return { text: `Live telemetry · ${telemetry.game ?? 'F1'}`, css: 'live' };
            case 'Listening': return { text: `Waiting for telemetry · UDP ${telemetry.port}`, css: 'idle' };
            case 'PortInUse': return { text: `UDP port ${telemetry.port} in use`, css: 'error' };
            case 'Failed': return { text: 'Telemetry failed to start', css: 'error' };
            default: return { text: 'Telemetry stopped', css: 'idle' };
        }
    });

    protected readonly telemetryProblem = computed(() => {
        const state = this.telemetry()?.state;
        return this.backendReachable() && (state === 'PortInUse' || state === 'Failed');
    });

    protected readonly preview = computed(() => {
        const widget = this.widgets().find(candidate => candidate.key === this.previewKey());
        if (!widget)
            return null;

        const scale = Math.min(1, previewMaxWidth / widget.baseWidth, previewMaxHeight / widget.baseHeight);
        return { widget, scale };
    });

    protected readonly obsSources = computed<ObsSource[]>(() => {
        const layout = this.layout();
        if (!layout)
            return [];

        const origin = window.location.origin;
        return [
            ...layout.widgets.map(widget => ({
                name: widget.displayName,
                url: `${origin}/desktop/widgets/${widget.key}`,
                size: `${widget.width} × ${widget.height}`,
            })),
            {
                name: 'Full overlay (same layout as in-game)',
                url: `${origin}/desktop/overlay`,
                size: `${layout.stageWidth} × ${layout.stageHeight}`,
            },
        ];
    });

    ngOnInit(): void {
        void this.refresh();
        this.pollTimer = setInterval(() => void this.refresh(), statusPollMs);
    }

    ngOnDestroy(): void {
        clearInterval(this.pollTimer);
    }

    protected showPreview(key: string): void {
        this.previewKey.set(key);
    }

    protected hidePreview(): void {
        this.previewKey.set(null);
    }

    protected changeScale(widget: WidgetPlacement, direction: number): void {
        const step = this.layout()?.scaleStep ?? 5;
        void this.layoutService.setScale(widget.key, widget.scale + direction * step);
    }

    protected reset(widget: WidgetPlacement): void {
        void this.layoutService.reset(widget.key);
    }

    protected toggleVisible(widget: WidgetPlacement): void {
        void this.layoutService.setVisible(widget.key, !widget.isVisible);
    }

    protected editLayout(): void {
        void this.layoutService.setEditing(true);
    }

    protected async retryTelemetry(): Promise<void> {
        try {
            const result = await this.statusService.retryTelemetry();
            this.retryFailed.set(!result.retried);
            this.telemetry.set(result.status);
        } catch {
            this.backendReachable.set(false);
        }
    }

    protected async setDemoData(event: Event): Promise<void> {
        const isEnabled = (event.target as HTMLInputElement).checked;
        this.demoData.set(isEnabled);
        await this.statusService.setDemoDataEnabled(isEnabled);
    }

    protected copyLabel(url: string): string {
        const feedback = this.copyFeedback();
        if (feedback?.url !== url)
            return 'Copy URL';
        return feedback.succeeded ? 'Copied' : 'Copy failed';
    }

    protected async copy(url: string): Promise<void> {
        const succeeded = await navigator.clipboard.writeText(url).then(() => true, () => false);
        const feedback = { url, succeeded };
        this.copyFeedback.set(feedback);
        setTimeout(() => {
            if (this.copyFeedback() === feedback)
                this.copyFeedback.set(null);
        }, 1500);
    }

    private async refresh(): Promise<void> {
        try {
            const [telemetry, demoData] = await Promise.all([
                this.statusService.getTelemetryStatus(),
                this.statusService.isDemoDataEnabled(),
            ]);
            this.telemetry.set(telemetry);
            this.demoData.set(demoData);
            this.backendReachable.set(true);
            if (telemetry.state !== 'PortInUse' && telemetry.state !== 'Failed')
                this.retryFailed.set(false);
        } catch {
            this.backendReachable.set(false);
        }
    }
}
