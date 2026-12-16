export const SpeedDifferenceKey = 'speed-difference';

export interface SpeedDifference {
    spectatedVehicleIdx: number;
    spectatedSpeed: number;
    spectatedPosition: number;
    followingVehicleIdx: number;
    followingSpeedDifference: number;
    followingPosition: number;
}