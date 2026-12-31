import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'duration',
})
export class DurationPipe implements PipeTransform {
  transform(seconds: number | null | undefined, roundTo: 'hour' | 'minute' = 'minute'): string {
    if (seconds == null || !Number.isFinite(seconds) || seconds < 0) {
      return '';
    }

    if (roundTo === 'hour') {
      const hours = Math.round(seconds / 3600);
      return `${hours}h`;
    }

    const totalMinutes = Math.round(seconds / 60);
    const hours = Math.floor(totalMinutes / 60);
    const minutes = totalMinutes % 60;

    if (hours === 0) {
      return `${minutes}m`;
    }

    if (minutes === 0) {
      return `${hours}h`;
    }

    return `${hours}h ${minutes}m`;
  }
}
