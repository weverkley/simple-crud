import { Component, OnInit } from '@angular/core';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { AsyncPipe, NgIf } from '@angular/common';
import { GenreService } from '../../core/services/genre.service';
import { CatalogStoreService } from '../../core/state/catalog-store.service';
import { GenreDialogComponent } from './genre-dialog.component';
import { Genre } from '../../core/models/genre';

@Component({
  selector: 'app-genres-page',
  imports: [
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatDialogModule,
    MatSnackBarModule,
    AsyncPipe,
    NgIf
  ],
  template: `
    <div>
      <h2>Generos</h2>
      <button mat-flat-button color="primary" (click)="openDialog()">Novo genero</button>

      <table mat-table [dataSource]="(genres$ | async) ?? []" class="mat-elevation-z1">
        <ng-container matColumnDef="name">
          <th mat-header-cell *matHeaderCellDef>Nome</th>
          <td mat-cell *matCellDef="let item">{{ item.name }}</td>
        </ng-container>

        <ng-container matColumnDef="description">
          <th mat-header-cell *matHeaderCellDef>Descricao</th>
          <td mat-cell *matCellDef="let item">{{ item.description || '-' }}</td>
        </ng-container>

        <ng-container matColumnDef="actions">
          <th mat-header-cell *matHeaderCellDef>Acoes</th>
          <td mat-cell *matCellDef="let item">
            <button mat-icon-button (click)="openDialog(item)" aria-label="Editar genero">
              <mat-icon>edit</mat-icon>
            </button>
            <button mat-icon-button color="warn" (click)="onDelete(item)" aria-label="Remover genero">
              <mat-icon>delete</mat-icon>
            </button>
          </td>
        </ng-container>

        <tr mat-header-row *matHeaderRowDef="displayedColumns"></tr>
        <tr mat-row *matRowDef="let row; columns: displayedColumns"></tr>
      </table>
    </div>
  `
})
export class GenresPageComponent implements OnInit {
  readonly displayedColumns = ['name', 'description', 'actions'];
  readonly genres$;

  constructor(
    private dialog: MatDialog,
    private snackBar: MatSnackBar,
    private genreService: GenreService,
    private store: CatalogStoreService
  ) {
    this.genres$ = this.store.genres$;
  }

  ngOnInit(): void {
    this.loadGenres();
  }

  openDialog(genre?: Genre): void {
    const dialogRef = this.dialog.open(GenreDialogComponent, {
      data: { genre }
    });

    dialogRef.afterClosed().subscribe((result) => {
      if (!result) return;

      if (genre) {
        this.genreService.update(genre.id, result).subscribe(() => {
          this.snackBar.open('Genero atualizado', 'Ok', { duration: 2000 });
          this.loadGenres();
        });
      } else {
        this.genreService.create(result).subscribe(() => {
          this.snackBar.open('Genero criado', 'Ok', { duration: 2000 });
          this.loadGenres();
        });
      }
    });
  }

  onDelete(genre: Genre): void {
    if (!confirm(`Remover genero "${genre.name}"?`)) return;

    this.genreService.delete(genre.id).subscribe(() => {
      this.snackBar.open('Genero removido', 'Ok', { duration: 2000 });
      this.loadGenres();
    });
  }

  private loadGenres(): void {
    this.genreService.getAll().subscribe((genres) => this.store.setGenres(genres));
  }
}
