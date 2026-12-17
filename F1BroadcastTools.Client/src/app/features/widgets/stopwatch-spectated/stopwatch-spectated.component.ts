import { Component, OnDestroy, OnInit, signal, ChangeDetectionStrategy } from '@angular/core';
import { StopwatchCar, StopwatchSpectated, StopwatchSpectatedKey } from '../../../shared/models/stopwatch.model';
import { WebSocketService } from '../../../core/services/websocket.service';
import { StopwatchBaseComponent } from '../stopwatch-base.component';
import { WidgetApiService } from '../widget-api.service';
import { StopwatchComponent } from "../stopwatch-list/stopwatch/stopwatch.component";


@Component({
    selector: 'stopwatch-spectated',
    imports: [StopwatchComponent],
    templateUrl: './stopwatch-spectated.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
    providers: [WebSocketService]
})
export class StopwatchSpectatedComponent extends StopwatchBaseComponent<StopwatchSpectated> implements OnInit, OnDestroy {
    car = signal<StopwatchCar | null>(null);

    constructor(private webSocketService: WebSocketService<StopwatchSpectated>,
                private widgetApi: WidgetApiService) { super(); }

    ngOnInit(): void {
        this.webSocketService.connect(this.widgetApi.getSocketUrl(StopwatchSpectatedKey));

        this.webSocketService.onMessage().subscribe(data => this.setState(data));
    }

    ngOnDestroy(): void {
        this.webSocketService.disconnect();
    }

    protected override setState(data: StopwatchSpectated): void {
        this.gameYear.set(data.gameYear);
        this.car.set(data.car);
        this.updateFastestLaps(data.fastestLap, data.secondFastestLap);
    }
}
