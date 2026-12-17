import { Component, OnInit, ChangeDetectionStrategy, computed, inject, input, model, output, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { form, FormField } from '@angular/forms/signals';
import { Subject } from 'rxjs';
import { debounceTime, distinctUntilChanged, switchMap } from 'rxjs/operators';
import { NgSelectComponent } from '@ng-select/ng-select';
import { PlayerService } from '../../services/player.service';
import { LookupDto } from '../../models/common';

@Component({
    selector: 'player-search',
    templateUrl: './player-search.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
    imports: [NgSelectComponent, FormField]
})
export class PlayerSearchComponent implements OnInit {
    private playerService = inject(PlayerService);

    selectedId = model<number>();
    selectedLabel = input<string>();
    onClear = output<void>();

    readonly selectedPlayer = form(this.selectedId);
    readonly searchSubject = new Subject<string>();

    private readonly initialPlayer = signal<LookupDto | null>(null);
    private readonly searchResults = toSignal(
        this.searchSubject.pipe(
            debounceTime(300),
            distinctUntilChanged(),
            switchMap(query => this.playerService.searchPlayers(query))
        ),
        { initialValue: [] }
    );

    readonly players = computed(() => {
        const initialPlayer = this.initialPlayer();
        const players = initialPlayer ? [initialPlayer, ...this.searchResults()] : this.searchResults();
        return [...new Map(players.map(p => [p.id, p])).values()];
    });

    ngOnInit(): void {
        const id = this.selectedId();
        const label = this.selectedLabel();
        if (id && label)
            this.initialPlayer.set({ id, label });
    }
}
