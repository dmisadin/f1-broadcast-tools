import { Component, ChangeDetectionStrategy, inject, signal } from "@angular/core";
import { RestService } from "../../../core/services/rest.service";
import { DriverOverrideDto } from "../../../shared/models/dtos";
import { DriverOverrideEndpoints } from "../../../shared/constants/apiUrls";
import { PlayerSearchComponent } from "../../../shared/components/player-search/player-search.component";
import { TeamLogoComponent } from "../../../shared/components/game/team-logo/team-logo.component";

@Component({
    selector: 'driver-overrides',
    templateUrl: 'driver-overrides.component.html',
    styleUrl: 'driver-overrides.component.css',
    changeDetection: ChangeDetectionStrategy.OnPush,
    imports: [PlayerSearchComponent, TeamLogoComponent]
})
export class DriverOverridesComponent {
    private restService = inject(RestService);

    readonly drivers = signal<DriverOverrideDto[]>([]);

    constructor() {
        this.refresh();
    }

    onPlayerChange(driverId: number, playerId?: number) {
        this.drivers.update(drivers => drivers.map(driver =>
            driver.id === driverId ? { ...driver, playerId } : driver
        ));
    }

    refresh() {
        this.restService.get<DriverOverrideDto[]>(DriverOverrideEndpoints.getAll)
            .subscribe(result => this.drivers.set(result));
    }

    update() {
        this.restService.post<DriverOverrideDto[]>(DriverOverrideEndpoints.update, this.drivers()).subscribe();
    }
}
