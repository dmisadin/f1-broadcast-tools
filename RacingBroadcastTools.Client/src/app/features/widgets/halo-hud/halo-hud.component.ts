
import { Component, computed, OnDestroy, OnInit, signal } from "@angular/core";
import { WebSocketService } from "../../../core/services/websocket.service";
import { HaloTelemetryDashboard, ERSDeployMode, HaloTelemetryKey } from "./halo-hud.model";
import { WidgetBaseComponent } from "../widget-base.component";
import { WidgetApiService } from "../widget-api.service";

@Component({
    selector: 'halo-hud',
    templateUrl: 'halo-hud.component.html',
    styleUrl: 'halo-hud.component.css',
    imports: [],
    providers: [WebSocketService],
})
export class HaloHudComponent extends WidgetBaseComponent<HaloTelemetryDashboard> implements OnInit, OnDestroy {
    carTelemetry = signal<HaloTelemetryDashboard | null>(null);
    ersDeployMode = ERSDeployMode;

    readonly teamColor = computed(() => this.carTelemetry()?.driver?.teamDetails?.primaryColor ?? 'white');
    readonly speedArcOffset = computed(() => roundTenth((1 - (this.carTelemetry()?.speed ?? 0) / 400) * 545));
    readonly rpmOffset = computed(() => roundTenth((this.carTelemetry()?.engineRPMPercentage ?? 1) * 464));
    readonly throttleTransform = computed(() => `translateY(${roundTenth((1 - (this.carTelemetry()?.throttle ?? 0)) * 156)}px)`);
    readonly brakeTransform = computed(() => `translateY(${roundTenth((1 - (this.carTelemetry()?.brake ?? 0)) * 150)}px)`);

    constructor(private webSocketService: WebSocketService<HaloTelemetryDashboard>,
                private widgetApi: WidgetApiService) { super(); }

    ngOnInit(): void {
        const placeholder = this.placeholderData();
        if (placeholder) {
            this.carTelemetry.set(placeholder);
            return;
        }
        this.webSocketService.connect(this.widgetApi.getSocketUrl(HaloTelemetryKey, this.demo()));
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

function roundTenth(value: number): number {
    return Math.round(value * 10) / 10;
}
