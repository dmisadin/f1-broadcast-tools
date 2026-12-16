import { ChangeDetectionStrategy, Component, computed, OnDestroy, OnInit, signal } from "@angular/core";
import { WebSocketService } from "../../../core/services/websocket.service";
import { Minimap, MinimapCar, MinimapKey } from "./minimap.model";
import { WidgetBaseComponent } from "../widget-base.component";
import { WidgetApiService } from "../widget-api.service";
import { CommonModule } from "@angular/common";

@Component({
    selector: 'minimap',
    templateUrl: 'minimap.component.html',
    styleUrl: 'minimap.component.css',
    imports: [CommonModule],
    providers: [WebSocketService],
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class MinimapComponent extends WidgetBaseComponent<Minimap> implements OnInit, OnDestroy {
    trackId = signal<number | null>(null);
    //spectatorCarIdx = signal<number | null>(null);
    //rotation = signal<number | null>(null);
    cars = signal<MinimapCar[] | null>(null);

    trackUrl = computed(() => {
        const trackId = this.trackId();
        if (trackId == null) 
            return '';
        return `images/tracks/${trackId}.svg`
    });

    constructor(private webSocketService: WebSocketService<Minimap>,
                private widgetApi: WidgetApiService) { super(); }

    ngOnInit(): void {
        const placeholder = this.placeholderData();
        if (placeholder) {
            this.setState(placeholder);
            return;
        }

        this.webSocketService.connect(this.widgetApi.getSocketUrl(MinimapKey));

        this.webSocketService.onMessage().subscribe((data: Minimap) => {
            this.setState(data);
        });
    }

    ngOnDestroy(): void {
        this.webSocketService.disconnect();
    }

    protected override setState(data: Minimap): void {
        this.trackId.set(data.trackId)
        //this.spectatorCarIdx.set(data.spectatorCarIdx)
        //this.rotation.set(data.rotation ?? 0);
        this.cars.set(data.cars);
    }
}
