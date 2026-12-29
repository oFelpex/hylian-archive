export interface EntrySummary {
  id: number;
  number: number;
  name: string;
  category: string;
  imgUrl: string | null;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}