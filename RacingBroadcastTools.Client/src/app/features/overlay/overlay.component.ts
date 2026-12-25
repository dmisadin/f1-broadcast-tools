import { Component, ChangeDetectionStrategy, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { RestService } from '../../core/services/rest.service';
import { NavigationService } from '../../core/services/navigation.service';
import { OverlayDto } from '../../shared/dtos/overlay.dto';
import { OverlayEndpoints } from '../../shared/constants/apiUrls';
import { WidgetType } from '../../shared/dtos/widget.dto';
import { WidgetDetails } from '../../shared/constants/widgets';

@Component({
    selector: 'overlay',
    imports: [RouterLink, RouterOutlet, RouterLinkActive],
    templateUrl: './overlay.component.html',
    styleUrl: './overlay.component.css',
    providers: [NavigationService]
})
export class OverlayComponent {
    private restService = inject(RestService);
    private navigationService = inject(NavigationService);

    readonly overlay = toSignal(
        this.restService.get<OverlayDto>(OverlayEndpoints.get(parseInt(this.navigationService.getId())))
    );
    WidgetType = WidgetType;
    WidgetDetails = WidgetDetails;

    onRowClick(id: number) {
        this.navigationService.navigateToRelative('widget', id.toString());
    }
}
