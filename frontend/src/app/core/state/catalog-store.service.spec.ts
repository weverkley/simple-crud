import { TestBed } from '@angular/core/testing';
import { CatalogStoreService } from './catalog-store.service';

describe('CatalogStoreService', () => {
  let service: CatalogStoreService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CatalogStoreService);
  });

  it('should create', () => {
    expect(service).toBeTruthy();
  });

  it('should update genres', (done) => {
    service.genres$.subscribe((genres) => {
      if (genres.length) {
        expect(genres[0].name).toBe('Fantasia');
        done();
      }
    });

    service.setGenres([
      {
        id: '1',
        name: 'Fantasia',
        description: 'Categoria de fantasia',
        createdAt: new Date().toISOString(),
        updatedAt: undefined,
        books: []
      }
    ]);
  });
});
