import { NgComponentOutlet } from '@angular/common';
import { Component, computed, input, Type } from '@angular/core';
import { HaloHudComponent } from '../../widgets/halo-hud/halo-hud.component';
import { MinimapComponent } from '../../widgets/minimap/minimap.component';
import { StopwatchListComponent } from '../../widgets/stopwatch-list/stopwatch-list.component';
import { StopwatchSpectatedComponent } from '../../widgets/stopwatch-spectated/stopwatch-spectated.component';
import { TimingTowerComponent } from '../../widgets/timing-tower/timing-tower.component';

const widgetComponents: Record<string, Type<unknown>> = {
    'halo-telemetry': HaloHudComponent,
    'timing-tower': TimingTowerComponent,
    'minimap': MinimapComponent,
    'stopwatch-spectated': StopwatchSpectatedComponent,
    'stopwatch-list': StopwatchListComponent,
};

@Component({
    selector: 'desktop-widget-host',
    imports: [NgComponentOutlet],
    template: `
        @if (component(); as component) {
            <ng-container *ngComponentOutlet="component; inputs: inputs()" />
        }
    `,
    styles: `:host { display: contents; }`,
})
export class WidgetHostComponent {
    key = input.required<string>();
    demo = input(false);

    protected readonly component = computed(() => widgetComponents[this.key()] ?? null);
    protected readonly inputs = computed(() => ({ demo: this.demo() }));
}
