import { Component, output, ChangeDetectionStrategy, inject, input, signal, computed } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { combineLatest, map, switchMap } from 'rxjs';
import { RestService } from '../../../../core/services/rest.service';
import { ChangeForServer } from '../../../../thirdparty/ng-datatable/modals';
import { GridRequest, GridResponse, GridStructure } from '../../../models/grid';
import { Endpoints } from '../../../models/common';
import { DataTableModule } from '../../../../thirdparty/ng-datatable/ng-datatable.module';

@Component({
    selector: 'grid',
    templateUrl: './grid.component.html',
    styleUrl: './grid.component.css',
    changeDetection: ChangeDetectionStrategy.OnPush,
    imports: [DataTableModule]
})
export class GridComponent<TDto> {
    private restService = inject(RestService);

    endpoints = input.required<Endpoints>();
    rowClick = output<TDto>();

    private readonly gridRequest = signal<GridRequest>({
        page: 1,
        pageSize: 25,
        filters: [],
        sortBy: "id",
        sortDirection: "asc",
        search: ""
    });

    readonly columns = toSignal(toObservable(this.endpoints).pipe(
        switchMap(endpoints => this.restService.get<GridStructure>(endpoints.getGridStructure)),
        map(result => result.columns)
    ));

    private readonly gridData = toSignal(
        combineLatest([toObservable(this.endpoints), toObservable(this.gridRequest)]).pipe(
            switchMap(([endpoints, request]) => this.restService.post<GridResponse<TDto>>(endpoints.getGridData, request))
        )
    );

    readonly rows = computed(() => this.gridData()?.records ?? []);
    readonly totalRows = computed(() => this.gridData()?.totalRecords ?? 0);

    onRowClick(item: TDto) {
        this.rowClick.emit(item);
    }

    changeServer(changeData: ChangeForServer) {
        this.gridRequest.set({
            page: changeData.currentPage,
            pageSize: changeData.pageSize,
            filters: changeData.columnFilters.map(filter => ({
                filterType: filter.condition,
                value: filter.value,
                property: filter.field
            })),
            sortBy: changeData.sortColumn,
            sortDirection: changeData.sortDirection,
            search: changeData.search,
        });
    }
}
