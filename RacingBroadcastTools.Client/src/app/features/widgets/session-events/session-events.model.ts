import { DriverBasicDetails } from "../../../shared/models/driver.model";

export const SessionEventsKey = 'session-events';

export interface SessionEvent {
    id: number;
    driver: DriverBasicDetails | null;
    involvedDriver: DriverBasicDetails | null;
    title: string;
    description: string | null;
}