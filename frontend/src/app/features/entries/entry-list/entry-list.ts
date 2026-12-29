import { Component, inject } from '@angular/core';
import { EntryApi } from '../../../core/services/entry-api';
import { toSignal } from '@angular/core/rxjs-interop';

@Component({
  imports: [],
  selector: 'ha-entry-list',
  styleUrl: './entry-list.scss',
  templateUrl: './entry-list.html',
})
export class EntryList {
  private readonly api = inject(EntryApi);

  protected readonly result = toSignal(this.api.getEntries('botw'));
}
