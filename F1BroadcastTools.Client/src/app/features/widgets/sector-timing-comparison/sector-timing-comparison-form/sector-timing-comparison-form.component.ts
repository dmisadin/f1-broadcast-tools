import { Component, computed, OnInit, signal, ChangeDetectionStrategy } from '@angular/core';
import { WidgetApiService } from '../../widget-api.service';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { DriverStateService } from '../../../../shared/services/states/driver-state.service';
import { NgSelectModule } from '@ng-select/ng-select';
import { TeamLogoComponent } from "../../../../shared/components/game/team-logo/team-logo.component";
import { GameYear } from '../../../../shared/models/Enumerations';
import { SectorTimingComparisonKey, SectorTimingComparisonSettings } from '../sector-timing-comparison.model';
import { RouterLink } from '@angular/router';

@Component({
    selector: 'sector-timing-comparison-form',
    imports: [FormsModule, NgSelectModule, ReactiveFormsModule, TeamLogoComponent, RouterLink],
    templateUrl: './sector-timing-comparison-form.component.html',
    changeDetection: ChangeDetectionStrategy.Eager,
    styleUrl: './sector-timing-comparison-form.component.css'
})
export class SectorTimingComparisonFormComponent implements OnInit {
    form: FormGroup;
    isLoading = signal(false);
    drivers = computed(() => Object.entries(this.driverState.driversSignal()).map(([k, v]) => ({
        id: k,
        label: v.name,
        teamId: v.teamId,
        gameYear: v.teamDetails?.gameYear
    })));
    selectedVehicleIdx = signal<number | null>(null);
    GameYear = GameYear;

    constructor(private widgetApi: WidgetApiService,
        private formBuilder: FormBuilder,
        private driverState: DriverStateService) {
    }

    ngOnInit(): void {
        this.form = this.formBuilder.group({
            vehicleIdx: [null],
            comparingVehicleIdx: [null],
            lapNumber: [null, Validators.max(255)]
        });
        this.isLoading.set(true);
        this.widgetApi.getSettings<SectorTimingComparisonSettings | null>(SectorTimingComparisonKey).subscribe(res => {
            this.isLoading.set(false);
            if (!res) return;
            this.form.patchValue({
                vehicleIdx: res.vehicleIdx ? `${res.vehicleIdx}` : null,
                comparingVehicleIdx: res.comparingVehicleIdx ? `${res.comparingVehicleIdx}` : null,
                lapNumber: res.lapNumber
            });
        });
    }

    onFormClear() {
        this.form.setValue({ vehicleIdx: null, comparingVehicleIdx: null, lapNumber: null })
    }

    onFormSubmit() {
        const formValue = this.form.value as SectorTimingComparisonSettings;
        const body = {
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
