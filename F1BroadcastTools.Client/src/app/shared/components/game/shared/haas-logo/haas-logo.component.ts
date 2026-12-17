import { Component, ChangeDetectionStrategy } from '@angular/core';
import { TeamLogoBase } from '../team-logo-base';

@Component({
  selector: 'haas-logo',
  imports: [],
  templateUrl: './haas-logo.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
  styleUrl: './haas-logo.component.css'
})
export class HaasLogoComponent extends TeamLogoBase {

}
