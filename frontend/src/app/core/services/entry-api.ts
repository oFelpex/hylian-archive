import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { EntrySummary, PagedResult } from '../models/entry';

@Injectable({ providedIn: 'root' })
export class EntryApi {
  private readonly http = inject(HttpClient);

  getEntries(game: string) {
    return this.http.get<PagedResult<EntrySummary>>(`${environment.apiUrl}/${game}/entries`);
  }
}