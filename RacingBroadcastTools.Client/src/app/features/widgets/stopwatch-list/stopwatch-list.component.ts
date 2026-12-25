import { Component, OnDestroy, OnInit, signal } from "@angular/core";

import { StopwatchComponent } from "./stopwatch/stopwatch.component";
import { WebSocketService } from "../../../core/services/websocket.service";
import { StopwatchList, StopwatchCar, StopwatchListKey } from "../../../shared/models/stopwatch.model";
import { StopwatchBaseComponent } from "../stopwatch-base.component";
import { WidgetApiService } from "../widget-api.service";

const leaveMilliseconds = 700;

interface StopwatchSlot {
    id: number;
    vehicleIdx: number;
    car: StopwatchCar;
    index: number;
    leavingSince: number | null;
    fading: boolean;
}

@Component({
    selector: 'stopwatch-list',
    templateUrl: 'stopwatch-list.component.html',
    styleUrl: 'stopwatch-list.component.css',
    imports: [StopwatchComponent],
    providers: [WebSocketService]
})
export class StopwatchListComponent extends StopwatchBaseComponent<StopwatchList> implements OnInit, OnDestroy {
    readonly slotStrideRem = 21;
    slots = signal<StopwatchSlot[]>([]);
    private nextSlotId = 0;

    constructor(private webSocketService: WebSocketService<StopwatchList>,
                private widgetApi: WidgetApiService) { super(); }

    ngOnInit(): void {
        const placeholder = this.placeholderData();
        if (placeholder) {
            this.setState(placeholder);
            return;
        }

        this.webSocketService.connect(this.widgetApi.getSocketUrl(StopwatchListKey, this.demo()));

        this.webSocketService.onMessage().subscribe((data: StopwatchList) => {
            this.setState(data);
        });
    }

    ngOnDestroy(): void {
        this.webSocketService.disconnect();
    }

    protected override setState(data: StopwatchList): void {
        this.gameYear.set(data.gameYear);
        this.slots.set(this.reconcile(data.cars ?? []));
        this.updateFastestLaps(data.fastestLap, data.secondFastestLap);
    }

    private reconcile(incoming: StopwatchCar[]): StopwatchSlot[] {
        const now = performance.now();
        const slots = this.slots()
            .filter(slot => slot.leavingSince === null || now - slot.leavingSince < leaveMilliseconds)
            .map(slot => ({ ...slot }));

        this.startLeaving(slots, new Set(incoming.map(car => car.vehicleIdx)), now);

        incoming.forEach((car, index) => {
            let slot = slots.find(candidate => candidate.leavingSince === null && candidate.vehicleIdx === car.vehicleIdx);
            if (!slot) {
                slot = { id: this.nextSlotId++, vehicleIdx: car.vehicleIdx, car, index, leavingSince: null, fading: false };
                slots.push(slot);
            }

            slot.car = car;
            slot.index = index;
        });

        return slots;
    }

    private startLeaving(slots: StopwatchSlot[], incoming: Set<number>, now: number): void {
        const active = slots
            .filter(slot => slot.leavingSince === null)
            .sort((a, b) => a.index - b.index);

        let leavingFront = 0;
        while (leavingFront < active.length && !incoming.has(active[leavingFront].vehicleIdx))
            leavingFront++;

        active.forEach((slot, position) => {
            if (incoming.has(slot.vehicleIdx))
                return;

            slot.leavingSince = now;
            if (position < leavingFront)
                slot.index -= leavingFront;
            else
                slot.fading = true;
        });
    }
}
