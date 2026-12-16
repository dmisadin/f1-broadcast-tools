import { SessionType, Weather } from "../../../shared/models/Enumerations";

export const WeatherForecastKey = 'weather-forecast';

export interface WeatherForecast {
    samples: WeatherForecastSample[];
    isNightRace: boolean;
}

export interface WeatherForecastSample {
    sessionType: SessionType;
    timeOffset: number;
    weather: Weather;
    rainPercentage: number;
}