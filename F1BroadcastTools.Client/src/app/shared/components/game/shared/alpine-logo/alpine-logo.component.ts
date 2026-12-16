import { Component, ChangeDetectionStrategy } from '@angular/core';
import { TeamLogoBase } from '../team-logo-base';

@Component({
  selector: 'alpine-logo',
  imports: [],
  templateUrl: './alpine-logo.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './alpine-logo.component.css'
})
export class AlpineLogoComponent extends TeamLogoBase {

}
