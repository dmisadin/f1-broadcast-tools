import { Component, computed, inject, input } from '@angular/core';
import { OverlayLayoutService } from '../overlay-layout.service';
import { WidgetHostComponent } from '../widget-host/widget-host.component';

@Component({
    selector: 'widget-source',
    imports: [WidgetHostComponent],
    template: `
        @if (placement(); as placement) {
            <div class="source" [style.width.px]="placement.width" [style.height.px]="placement.height">
                <div class="content" [style.width.px]="placement.baseWidth" [style.height.px]="placement.baseHeight"
                     [style.transform]="'scale(' + placement.scale / 100 + ')'">
                    <desktop-widget-host [key]="placement.key" />
                </div>
            </div>
        }
    `,
    styles: `
        .source { overflow: hidden; }
        .content { transform-origin: 0 0; }
    `,
})
export class WidgetSourceComponent {
    private readonly layout = inject(OverlayLayoutService).layout;

    key = input.required<string>();

    protected readonly placement = computed(() => this.layout()?.widgets.find(widget => widget.key === this.key()) ?? null);
}
