import { Component, computed, OnInit, signal } from '@angular/core';
import { WidgetBaseComponent } from '../widget-base.component';
import { WeatherForecast, WeatherForecastKey, WeatherForecastSample } from './weather-forecast.model';
import { WidgetApiService } from '../widget-api.service';
import { SessionShortLabels, WeatherLabels } from '../../../shared/constants/widgets';
import { CommonModule } from '@angular/common';
import { SessionType } from '../../../shared/models/Enumerations';

@Component({
    selector: 'weather-forecast',
    imports: [CommonModule],
    templateUrl: './weather-forecast.component.html',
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
