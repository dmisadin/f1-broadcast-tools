import { Component, computed, signal, ChangeDetectionStrategy, inject } from '@angular/core';
import { form, FormField, FormRoot } from '@angular/forms/signals';
import { GameYear } from '../../../../shared/models/Enumerations';
import { DriverStateService } from '../../../../shared/services/states/driver-state.service';
import { NgSelectComponent } from '@ng-select/ng-select';

import { LookupDto } from '../../../../shared/models/common';
import { RouterLink } from "@angular/router";
import { WidgetApiService } from '../../widget-api.service';
import { TyreStintComparisonKey } from '../tyre-stint-comparison.model';

@Component({
	selector: 'tyre-stint-comparison-form',
	imports: [FormField, FormRoot, NgSelectComponent, RouterLink],
	templateUrl: './tyre-stint-comparison-form.component.html',
	changeDetection: ChangeDetectionStrategy.OnPush,
	styleUrl: './tyre-stint-comparison-form.component.css'
})
export class TyreStintComparisonFormComponent {
	private widgetApi = inject(WidgetApiService);
	private driverState = inject(DriverStateService);

	private readonly model = signal<{ selectedVehicles: LookupDto[] }>({ selectedVehicles: [] });
	readonly settingsForm = form(this.model);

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
		this.widgetApi.getSettings<LookupDto[]>(TyreStintComparisonKey)
			.subscribe({
				next: res => this.model.set({ selectedVehicles: res }),
				error: () => this.isLoading.set(false),
				complete: () => this.isLoading.set(false)
			});
	}

	onFormSubmit() {
		const selectedVehicles = this.model().selectedVehicles.map(lookup => Number(lookup.id));

		this.isLoading.set(true);
		this.widgetApi.updateSettings(TyreStintComparisonKey, selectedVehicles).subscribe(() => {
			this.isLoading.set(false);
		});
	}

	onFormClear() {
		this.model.set({ selectedVehicles: [] });
	}
}
