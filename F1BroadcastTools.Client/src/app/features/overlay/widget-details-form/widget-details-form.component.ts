import { ChangeDetectionStrategy, Component, effect, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { map } from 'rxjs';
import { TabStructure } from '../../../shared/models/common';
import { ActivatedRoute, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { SharedFormService } from '../../../shared/services/shared-form.service';
import { RestService } from '../../../core/services/rest.service';
import { WidgetEndpoints } from '../../../shared/constants/apiUrls';
import { WidgetDto } from '../../../shared/dtos/widget.dto';

@Component({
    selector: 'widget-details-form',
    imports: [RouterOutlet, RouterLink, RouterLinkActive],
    templateUrl: './widget-details-form.component.html',
    styleUrl: './widget-details-form.component.css',
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class WidgetDetailsFormComponent {
    private activatedRoute = inject(ActivatedRoute);
    private sharedFormService = inject(SharedFormService);
    private restService = inject(RestService);

    readonly widgetId = toSignal<number | null>(this.activatedRoute.params.pipe(
        map(params => +params['id'])),
        { initialValue: null }
    );

    tabs: TabStructure[] = [
        { title: 'General', route: "/general" },
        { title: 'Streaming info', route: "/streaming-info" }
    ];
    private readonly currentWidget = signal<WidgetDto | null>(null);

    constructor() {
        effect(() => {
            const id = this.widgetId();
            if (id)
                this.reload(id);
        });
    }

    submit() {
        const widgetDto = {
            ...this.currentWidget(),
            ...this.sharedFormService.model()
        };
        this.restService.post(WidgetEndpoints.update, widgetDto).subscribe();
    }

    discard() {
        // reload data from backend
    }

    reload(widgetId: number) {
        this.restService.get<WidgetDto>(WidgetEndpoints.get(widgetId)).subscribe(result => {
            this.currentWidget.set(result);
            this.sharedFormService.model.set({ positionX: result.positionX, positionY: result.positionY });
        });
    }
}
