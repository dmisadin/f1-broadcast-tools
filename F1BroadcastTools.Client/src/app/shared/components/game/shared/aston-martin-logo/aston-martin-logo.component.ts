import { Component, ChangeDetectionStrategy } from '@angular/core';
import { TeamLogoBase } from '../team-logo-base';

@Component({
  selector: 'aston-martin-logo',
  imports: [],
  templateUrl: './aston-martin-logo.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
  styleUrl: './aston-martin-logo.component.css'
})
export class AstonMartinLogoComponent extends TeamLogoBase {

}
