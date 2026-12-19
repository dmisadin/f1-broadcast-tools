import { Component, ChangeDetectionStrategy } from '@angular/core';
import { TeamLogoBase } from '../team-logo-base';

@Component({
  selector: 'ferrari-logo',
  imports: [],
  templateUrl: './ferrari-logo.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
  styleUrl: './ferrari-logo.component.css'
})
export class FerrariLogoComponent extends TeamLogoBase {

}
