import { Component, computed, OnDestroy, OnInit, signal } from "@angular/core";
import { WebSocketService } from "../../../core/services/websocket.service";
import { Minimap, MinimapCar, MinimapKey } from "./minimap.model";
import { WidgetBaseComponent } from "../widget-base.component";
import { WidgetApiService } from "../widget-api.service";


@Component({
    selector: 'minimap',
    templateUrl: 'minimap.component.html',
    styleUrl: 'minimap.component.css',
    imports: [],
    providers: [WebSocketService],
})
export class MinimapComponent extends WidgetBaseComponent<Minimap> implements OnInit, OnDestroy {
    trackId = signal<number | null>(null);
    cars = signal<MinimapCar[] | null>(null);
    private aspectRatio = signal<number | null>(null);

    trackUrl = computed(() => {
        const trackId = this.trackId();
        if (trackId == null) 
            return '';
        return `images/tracks/${trackId}.svg`
    });

    trackSize = computed(() => {
        const aspectRatio = this.aspectRatio();
        if (aspectRatio == null)
            return null;

        const width = aspectRatio >= 1 ? 100 : 100 * aspectRatio;
        const height = aspectRatio >= 1 ? 100 / aspectRatio : 100;
        return { width: `${width}%`, height: `${height}%` };
    });

    constructor(private webSocketService: WebSocketService<Minimap>,
                private widgetApi: WidgetApiService) { super(); }

    ngOnInit(): void {
        const placeholder = this.placeholderData();
        if (placeholder) {
            this.setState(placeholder);
            return;
        }

        this.webSocketService.connect(this.widgetApi.getSocketUrl(MinimapKey, this.demo()));

        this.webSocketService.onMessage().subscribe((data: Minimap) => {
            this.setState(data);
        });
    }

    ngOnDestroy(): void {
        this.webSocketService.disconnect();
    }

    onTrackLoaded(event: Event): void {
        const image = event.target as HTMLImageElement;
        if (image.naturalWidth > 0 && image.naturalHeight > 0)
            this.aspectRatio.set(image.naturalWidth / image.naturalHeight);
    }

    protected override setState(data: Minimap): void {
        this.trackId.set(data.trackId);
        this.cars.set(data.cars);
    }
}
