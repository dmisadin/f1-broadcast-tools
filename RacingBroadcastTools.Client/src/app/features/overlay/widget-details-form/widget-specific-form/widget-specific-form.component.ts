import { Component, ChangeDetectionStrategy, inject } from '@angular/core';
import { FormRoot } from '@angular/forms/signals';
import { SharedFormService } from '../../../../shared/services/shared-form.service';

@Component({
    selector: 'widget-specific-form',
    imports: [FormRoot],
    templateUrl: './widget-specific-form.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
    styleUrl: './widget-specific-form.component.css'
})
export class WidgetSpecificFormComponent {
    readonly form = inject(SharedFormService).form;
}
