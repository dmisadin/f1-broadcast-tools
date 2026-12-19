import { Component, ChangeDetectionStrategy, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { RouterLink, RouterOutlet } from '@angular/router';
import { OverlayEndpoints } from '../../../shared/constants/apiUrls';
import { OverlayDto } from '../../../shared/dtos/overlay.dto';
import { BaseListComponent } from '../../../shared/components/list/base-list.component';
import { NavigationService } from '../../../core/services/navigation.service';
import { RestService } from '../../../core/services/rest.service';

@Component({
    selector: 'overlay-list',
    imports: [RouterLink, RouterOutlet],
    templateUrl: './overlay-list.component.html',
    styleUrl: './overlay-list.component.css',
    changeDetection: ChangeDetectionStrategy.OnPush,
    providers: [NavigationService]
})
export class OverlayListComponent extends BaseListComponent {
    private restService = inject(RestService);

    protected override pageTitle: string = "Overlays";
    readonly overlays = toSignal(
        this.restService.get<OverlayDto[]>(OverlayEndpoints.customEndpoint("get-all")),
        { initialValue: [] }
    );

    onRowClick(id: number) {
        this.navigationService.navigateToRelative(id.toString());
    }
}
