import { Component, ChangeDetectionStrategy } from '@angular/core';
import { RouterOutlet } from "@angular/router";
import { SidebarComponent } from '../../shared/components/sidebar/sidebar.component';

@Component({
    selector: 'settings',
    imports: [RouterOutlet, SidebarComponent],
    templateUrl: './settings.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
    styleUrl: './settings.component.css'
})
export class SettingsComponent {

}
