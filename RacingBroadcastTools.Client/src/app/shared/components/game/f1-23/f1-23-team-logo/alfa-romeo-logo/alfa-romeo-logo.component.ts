import { Component, ChangeDetectionStrategy } from '@angular/core';
import { TeamLogoBase } from '../../../shared/team-logo-base';

@Component({
  selector: 'alfa-romeo-logo',
  imports: [],
  templateUrl: './alfa-romeo-logo.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
  styleUrl: './alfa-romeo-logo.component.css'
})
export class AlfaRomeoLogoComponent extends TeamLogoBase {

}
