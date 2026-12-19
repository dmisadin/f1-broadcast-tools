import { Component, computed, OnInit, signal, ChangeDetectionStrategy } from '@angular/core';
import { WidgetBaseComponent } from '../widget-base.component';
import { WeatherForecast, WeatherForecastKey, WeatherForecastSample } from './weather-forecast.model';
import { WidgetApiService } from '../widget-api.service';
import { SessionShortLabels, WeatherLabels } from '../../../shared/constants/widgets';

import { SessionType } from '../../../shared/models/Enumerations';

@Component({
    selector: 'weather-forecast',
    imports: [],
    templateUrl: './weather-forecast.component.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
    styleUrl: './weather-forecast.component.css'
})
export class WeatherForecastComponent extends WidgetBaseComponent<WeatherForecast> implements OnInit {
    weatherForecast = signal<WeatherForecast | null>(null);
    WeatherLabels = WeatherLabels;
    SessionShortLabels = SessionShortLabels;

    constructor(private widgetApi: WidgetApiService) { super(); }

    ngOnInit(): void {
        this.widgetApi.getData<WeatherForecast | null>(WeatherForecastKey)
            .subscribe(data => data && this.setState(data));
    }

    protected override setState(data: WeatherForecast): void {
        this.weatherForecast.set(data);
    }
}
