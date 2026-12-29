import { TestBed } from '@angular/core/testing';
import { EntryApi } from './entry-api';

describe('EntryApi', () => {
  let service: EntryApi;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(EntryApi);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
