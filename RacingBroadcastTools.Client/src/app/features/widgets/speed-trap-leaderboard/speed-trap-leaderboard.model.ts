import { DriverBasicDetails } from "../../../shared/models/driver.model";

export const SpeedTrapLeaderboardKey = 'speed-trap-leaderboard';

export interface SpeedTrapLeaderboard {
    vehicleIdx: number;
    driver: DriverBasicDetails;
    speed: number;
    ordinalNumber: number;
    needDivider: boolean;
}

export interface SpeedTrapLeaderboardSettings {
    selectedVehicles: number[];
}