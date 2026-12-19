import { Component, computed, inject, signal, ChangeDetectionStrategy } from '@angular/core';
import { GameYear } from '../../../shared/models/Enumerations';
import { WidgetBaseComponent } from '../widget-base.component';
import { WidgetApiService } from '../widget-api.service';
import { TyreStintComparison, TyreStintComparisonKey } from './tyre-stint-comparison.model';
import { TeamLogoComponent } from "../../../shared/components/game/team-logo/team-logo.component";

@Component({
	selector: 'tyre-stint-comparison',
	imports: [TeamLogoComponent],
	templateUrl: './tyre-stint-comparison.component.html',
	changeDetection: ChangeDetectionStrategy.OnPush,
	styleUrl: './tyre-stint-comparison.component.css'
})
export class TyreStintComparisonComponent extends WidgetBaseComponent<TyreStintComparison> {
	private widgetApi = inject(WidgetApiService);

	state = signal<TyreStintComparison | null>(null);
	doesLapHavePitStop = computed(() => {
		let totalLaps: boolean[] = [];
		let state = this.state();
		if (!state) return totalLaps;

		for (let i = 0; i < state.totalLaps; i++) {
			totalLaps.push(!!state.pitStopLapMarkers.find(lap => lap === i + 1));
		}
		return totalLaps;
	});

	ngOnInit(): void {
		this.widgetApi.getData<TyreStintComparison>(TyreStintComparisonKey)
			.subscribe(res => this.setState(res));
	}

	protected override setState(data: TyreStintComparison): void {
		this.state.set(data);
	}
}
