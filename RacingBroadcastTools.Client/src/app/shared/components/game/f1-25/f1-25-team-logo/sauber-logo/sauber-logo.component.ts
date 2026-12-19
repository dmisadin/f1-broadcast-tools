import { Component, ChangeDetectionStrategy } from '@angular/core';
import { TeamLogoBase } from '../../../shared/team-logo-base';

@Component({
  selector: 'sauber-logo',
  imports: [],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './sauber-logo.component.html'
})
export class SauberLogoComponent extends TeamLogoBase {

}
