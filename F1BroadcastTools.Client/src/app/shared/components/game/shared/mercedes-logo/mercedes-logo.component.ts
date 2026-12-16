import { Component, ChangeDetectionStrategy } from '@angular/core';
import { TeamLogoBase } from '../team-logo-base';

@Component({
  selector: 'mercedes-logo',
  imports: [],
  templateUrl: './mercedes-logo.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './mercedes-logo.component.css'
})
export class MercedesLogoComponent extends TeamLogoBase {
}
