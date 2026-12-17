import { Component, ChangeDetectionStrategy } from '@angular/core';
import { TeamLogoBase } from '../team-logo-base';

@Component({
  selector: 'red-bull-racing-logo',
  imports: [],
  templateUrl: './red-bull-racing-logo.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
  styleUrl: './red-bull-racing-logo.component.css'
})
export class RedBullRacingLogoComponent extends TeamLogoBase {

}
