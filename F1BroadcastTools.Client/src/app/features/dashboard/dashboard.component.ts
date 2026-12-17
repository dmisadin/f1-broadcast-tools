import { Component, ChangeDetectionStrategy } from '@angular/core';
import { SectorTimingComparisonFormComponent } from "../widgets/sector-timing-comparison/sector-timing-comparison-form/sector-timing-comparison-form.component";
import { SpeedTrapLeaderboardFormComponent } from "../widgets/speed-trap-leaderboard/speed-trap-leaderboard-form/speed-trap-leaderboard-form.component";
import { TyreStintComparisonFormComponent } from "../widgets/tyre-stint-comparison/tyre-stint-comparison-form/tyre-stint-comparison-form.component";

@Component({
    selector: 'dashboard',
    imports: [SectorTimingComparisonFormComponent, SpeedTrapLeaderboardFormComponent, TyreStintComparisonFormComponent],
    templateUrl: './dashboard.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
    styleUrl: './dashboard.component.css'
})
export class DashboardComponent {

}
