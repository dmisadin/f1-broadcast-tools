import { Component, inject, OnInit, signal, ChangeDetectionStrategy } from '@angular/core';
import { WidgetBaseComponent } from '../widget-base.component';
import { SpeedTrapLeaderboard, SpeedTrapLeaderboardKey } from './speed-trap-leaderboard.model';
import { WidgetApiService } from '../widget-api.service';
import { TeamLogoComponent } from "../../../shared/components/game/team-logo/team-logo.component";
import { GameYear } from '../../../shared/models/Enumerations';

@Component({
	selector: 'speed-trap-leaderboard',
	imports: [TeamLogoComponent],
	templateUrl: './speed-trap-leaderboard.component.html',
	changeDetection: ChangeDetectionStrategy.OnPush,
	styleUrl: './speed-trap-leaderboard.component.css'
})
export class SpeedTrapLeaderboardComponent extends WidgetBaseComponent<SpeedTrapLeaderboard[]> implements OnInit {
	private widgetApi = inject(WidgetApiService);

	cars = signal<SpeedTrapLeaderboard[]>([])
	GameYear = GameYear;

	ngOnInit(): void {
		this.widgetApi.getData<SpeedTrapLeaderboard[] | null>(SpeedTrapLeaderboardKey).subscribe(res => {
			this.setState(res ?? []);
		});
	}

	protected override setState(data: SpeedTrapLeaderboard[]): void {
		this.cars.set(data);
	}
}
