import { Component, computed, OnInit, signal, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { GameYear } from '../../../../shared/models/Enumerations';
import { DriverStateService } from '../../../../shared/services/states/driver-state.service';
import { NgSelectComponent } from '@ng-select/ng-select';

import { LookupDto } from '../../../../shared/models/common';
import { RouterLink, RouterModule } from "@angular/router";
import { WidgetApiService } from '../../widget-api.service';
import { TyreStintComparisonKey } from '../tyre-stint-comparison.model';

@Component({
	selector: 'tyre-stint-comparison-form',
	imports: [ReactiveFormsModule, NgSelectComponent, RouterLink, RouterModule],
	templateUrl: './tyre-stint-comparison-form.component.html',
	changeDetection: ChangeDetectionStrategy.Eager,
	styleUrl: './tyre-stint-comparison-form.component.css'
})
export class TyreStintComparisonFormComponent implements OnInit {
	form: FormGroup;
	isLoading = signal(false);
	drivers = computed(() => Object.entries(this.driverState.driversSignal()).map(([k, v]) => ({
		id: k,
		label: v.name,
		teamId: v.teamId,
		gameYear: v.teamDetails?.gameYear
	})));
	GameYear = GameYear;

	constructor (private widgetApi: WidgetApiService,
		private formBuilder: FormBuilder,
		private driverState: DriverStateService) 
	{ }

	ngOnInit(): void {
		this.form = this.formBuilder.group({
			selectedVehicles: new FormControl<LookupDto[]>([], { nonNullable: true })
		});

		this.isLoading.set(true);
		this.widgetApi.getSettings<LookupDto[]>(TyreStintComparisonKey)
			.subscribe({
				next: res => this.form.setValue({ selectedVehicles: res }),
				error: () => this.isLoading.set(false),
				complete: () => this.isLoading.set(false)
			});
	}

	onFormSubmit() {
		const selectedVehicles = this.form.value.selectedVehicles.map((lookup: LookupDto) => Number(lookup.id));

		this.isLoading.set(true);
		this.widgetApi.updateSettings(TyreStintComparisonKey, selectedVehicles).subscribe(() => {
			this.isLoading.set(false);
		});
	}

	onFormClear() {
		this.form.setValue({ selectedVehicles: [] });
	}
}
