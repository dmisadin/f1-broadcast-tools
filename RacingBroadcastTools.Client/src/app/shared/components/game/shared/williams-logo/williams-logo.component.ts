import { Component, ChangeDetectionStrategy } from '@angular/core';
import { TeamLogoBase } from '../team-logo-base';

@Component({
  selector: 'williams-logo',
  imports: [],
  templateUrl: './williams-logo.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
  styleUrl: './williams-logo.component.css'
})
export class WilliamsLogoComponent extends TeamLogoBase {

}
