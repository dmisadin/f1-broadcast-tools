import { Component, computed, signal, ChangeDetectionStrategy, inject } from '@angular/core';
import { form, FormField, FormRoot, max } from '@angular/forms/signals';
import { WidgetApiService } from '../../widget-api.service';
import { DriverStateService } from '../../../../shared/services/states/driver-state.service';
import { NgSelectModule } from '@ng-select/ng-select';
import { TeamLogoComponent } from "../../../../shared/components/game/team-logo/team-logo.component";
import { GameYear } from '../../../../shared/models/Enumerations';
import { SectorTimingComparisonKey, SectorTimingComparisonSettings } from '../sector-timing-comparison.model';
import { RouterLink } from '@angular/router';

interface SectorTimingComparisonFormModel {
    vehicleIdx: string | null;
    comparingVehicleIdx: string | null;
    lapNumber: number | null;
}

const emptyModel: SectorTimingComparisonFormModel = { vehicleIdx: null, comparingVehicleIdx: null, lapNumber: null };

@Component({
    selector: 'sector-timing-comparison-form',
    imports: [FormField, FormRoot, NgSelectModule, TeamLogoComponent, RouterLink],
    templateUrl: './sector-timing-comparison-form.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
    styleUrl: './sector-timing-comparison-form.component.css'
})
export class SectorTimingComparisonFormComponent {
    private widgetApi = inject(WidgetApiService);
    private driverState = inject(DriverStateService);

    private readonly model = signal<SectorTimingComparisonFormModel>(emptyModel);
    readonly settingsForm = form(this.model, s => {
        max(s.lapNumber, 255);
    });

    isLoading = signal(false);
    drivers = computed(() => Object.entries(this.driverState.driversSignal()).map(([k, v]) => ({
        id: k,
        label: v.name,
        teamId: v.teamId,
        gameYear: v.teamDetails?.gameYear
    })));
    GameYear = GameYear;

    constructor() {
        this.isLoading.set(true);
        this.widgetApi.getSettings<SectorTimingComparisonSettings | null>(SectorTimingComparisonKey).subscribe(res => {
            this.isLoading.set(false);
            if (!res) return;
            this.model.set({
                vehicleIdx: res.vehicleIdx ? `${res.vehicleIdx}` : null,
                comparingVehicleIdx: res.comparingVehicleIdx ? `${res.comparingVehicleIdx}` : null,
                lapNumber: res.lapNumber
            });
        });
    }

    onFormClear() {
        this.model.set(emptyModel);
    }

    onFormSubmit() {
        if (this.settingsForm().invalid())
            return;

        const formValue = this.model();
        const body: SectorTimingComparisonSettings = {
            vehicleIdx: formValue.vehicleIdx ? Number(formValue.vehicleIdx) : null,
            comparingVehicleIdx: formValue.comparingVehicleIdx ? Number(formValue.comparingVehicleIdx) : null,
            lapNumber: formValue.lapNumber
        };

        this.isLoading.set(true);
        this.widgetApi.updateSettings<SectorTimingComparisonSettings>(SectorTimingComparisonKey, body).subscribe(() => {
            this.isLoading.set(false);
        });
    }
}
