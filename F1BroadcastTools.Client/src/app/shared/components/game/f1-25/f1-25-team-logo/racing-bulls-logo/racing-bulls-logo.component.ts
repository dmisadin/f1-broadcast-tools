import { Component, ChangeDetectionStrategy } from '@angular/core';
import { TeamLogoBase } from '../../../shared/team-logo-base';

@Component({
  selector: 'racing-bulls-logo',
  imports: [],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './racing-bulls-logo.component.html'
})
export class RacingBullsLogoComponent extends TeamLogoBase {
}
