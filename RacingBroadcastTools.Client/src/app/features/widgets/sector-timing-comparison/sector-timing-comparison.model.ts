import { DriverBasicDetails } from "../../../shared/models/driver.model";
import { SectorTimeStatus } from "../../../shared/models/stopwatch.model";

export const SectorTimingComparisonKey = 'sector-timing-comparison';

export interface PreviousLapSectorComparison {
    lapNumber: number;
    driverPreviousLapDetails: DriverPreviousLapDetails;
    comparingDriverPreviousLapDetails: DriverPreviousLapDetails;
}

export interface DriverPreviousLapDetails {
    position: number;
    vehicleIdx: number;
    visualTyreCompound: string;
    driver: DriverBasicDetails;
    lapTiming: LapTiming;
}

export interface LapTiming {
    lapTime: string;
    sector1Time: string;
    sector2Time: string;
    sector3Time: string;
    lapTimeStatus?: SectorTimeStatus;
    sector1TimeStatus?: SectorTimeStatus;
    sector2TimeStatus?: SectorTimeStatus;
    sector3TimeStatus?: SectorTimeStatus;
}

export interface SectorTimingComparisonSettings {
    vehicleIdx: number | null;
    comparingVehicleIdx: number | null;
    lapNumber: number | null;
}