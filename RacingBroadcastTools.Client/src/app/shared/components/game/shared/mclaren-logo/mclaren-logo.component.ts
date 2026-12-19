import { Component, ChangeDetectionStrategy } from '@angular/core';
import { TeamLogoBase } from '../team-logo-base';

@Component({
  selector: 'mclaren-logo',
  imports: [],
  templateUrl: './mclaren-logo.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
  styleUrl: './mclaren-logo.component.css'
})
export class MclarenLogoComponent extends TeamLogoBase {

}
