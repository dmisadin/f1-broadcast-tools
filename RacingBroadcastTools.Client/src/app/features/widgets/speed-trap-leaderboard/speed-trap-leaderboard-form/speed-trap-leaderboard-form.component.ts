import { Component, computed, signal, ChangeDetectionStrategy, inject } from '@angular/core';
import { form, FormField, FormRoot } from '@angular/forms/signals';
import { GameYear } from '../../../../shared/models/Enumerations';
import { DriverStateService } from '../../../../shared/services/states/driver-state.service';
import { SpeedTrapLeaderboardKey, SpeedTrapLeaderboardSettings } from '../speed-trap-leaderboard.model';
import { WidgetApiService } from '../../widget-api.service';
import { NgSelectComponent } from '@ng-select/ng-select';

import { LookupDto } from '../../../../shared/models/common';
import { RouterLink } from "@angular/router";

@Component({
	selector: 'speed-trap-leaderboard-form',
	imports: [FormField, FormRoot, NgSelectComponent, RouterLink],
	templateUrl: './speed-trap-leaderboard-form.component.html',
	changeDetection: ChangeDetectionStrategy.OnPush,
	styleUrl: './speed-trap-leaderboard-form.component.css'
})
export class SpeedTrapLeaderboardFormComponent {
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
		this.widgetApi.getSettings<SpeedTrapLeaderboardSettings | null>(SpeedTrapLeaderboardKey)
			.subscribe({
				next: res => {
					if (!res?.selectedVehicles) return;

					const selectedLookups = res.selectedVehicles.map(idx => (
						{
							id: idx,
							label: this.drivers().find(d => Number(d.id) == idx)?.label || ""
						}));

					this.model.set({ selectedVehicles: selectedLookups });
				},
				error: () => this.isLoading.set(false),
				complete: () => this.isLoading.set(false)
			});
	}

	onFormSubmit() {
		const selectedVehicles = this.model().selectedVehicles.map(lookup => Number(lookup.id));

		this.isLoading.set(true);
		this.widgetApi.updateSettings<SpeedTrapLeaderboardSettings>(SpeedTrapLeaderboardKey, { selectedVehicles: selectedVehicles }).subscribe(() => {
			this.isLoading.set(false);
		});
	}

	onFormClear() {
		this.model.set({ selectedVehicles: [] });
	}
}
