
import { Component, signal, ChangeDetectionStrategy } from "@angular/core";
import { WebSocketService } from "../../../core/services/websocket.service";
import { HaloTelemetryDashboard, ERSDeployMode, HaloTelemetryKey } from "./halo-hud.model";
import { WidgetBaseComponent } from "../widget-base.component";
import { WidgetApiService } from "../widget-api.service";

@Component({
    selector: 'halo-hud',
    templateUrl: 'halo-hud.component.html',
    styleUrl: 'halo-hud.component.css',
    imports: [],
    changeDetection: ChangeDetectionStrategy.OnPush,
    providers: [WebSocketService],
})
export class HaloHudComponent extends WidgetBaseComponent<HaloTelemetryDashboard> {
    carTelemetry = signal<HaloTelemetryDashboard | null>(null);
    ersDeployMode = ERSDeployMode;

    constructor(private webSocketService: WebSocketService<HaloTelemetryDashboard>,
                private widgetApi: WidgetApiService) { super(); }

    ngOnInit(): void {
        const placeholder = this.placeholderData();
        if (placeholder) {
            this.carTelemetry.set(placeholder);
            return;
        }
        this.webSocketService.connect(this.widgetApi.getSocketUrl(HaloTelemetryKey));
        this.webSocketService.onMessage().subscribe((data: HaloTelemetryDashboard) => {
            this.carTelemetry.set(data);
        });
    }

    ngOnDestroy(): void {
        this.webSocketService.disconnect();
    }

    protected override setState(data: HaloTelemetryDashboard): void {
        throw new Error("Method not implemented.");
    }
}