import { Component, OnInit } from '@angular/core';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { AsyncPipe } from '@angular/common';
import { AuthorService } from '../../core/services/author.service';
import { CatalogStoreService } from '../../core/state/catalog-store.service';
import { AuthorDialogComponent } from './author-dialog.component';
import { Author } from '../../core/models/author';

@Component({
  selector: 'app-authors-page',
  imports: [
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatDialogModule,
    MatSnackBarModule,
    AsyncPipe
  ],
  template: `
    <div>
      <h2>Autores</h2>
      <button mat-flat-button color="primary" (click)="openDialog()">Novo autor</button>

      <table mat-table [dataSource]="(authors$ | async) ?? []" class="mat-elevation-z1">
        <ng-container matColumnDef="name">
          <th mat-header-cell *matHeaderCellDef>Nome</th>
          <td mat-cell *matCellDef="let item">{{ item.name }}</td>
        </ng-container>

        <ng-container matColumnDef="birthDate">
          <th mat-header-cell *matHeaderCellDef>Nascimento</th>
          <td mat-cell *matCellDef="let item">{{ item.birthDate || '-' }}</td>
        </ng-container>

        <ng-container matColumnDef="actions">
          <th mat-header-cell *matHeaderCellDef>Acoes</th>
          <td mat-cell *matCellDef="let item">
            <button mat-icon-button (click)="openDialog(item)" aria-label="Editar autor">
              <mat-icon>edit</mat-icon>
            </button>
            <button mat-icon-button color="warn" (click)="onDelete(item)" aria-label="Remover autor">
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
export class AuthorsPageComponent implements OnInit {
  readonly displayedColumns = ['name', 'birthDate', 'actions'];
  readonly authors$;

  constructor(
    private dialog: MatDialog,
    private snackBar: MatSnackBar,
    private authorService: AuthorService,
    private store: CatalogStoreService
  ) {
    this.authors$ = this.store.authors$;
  }

  ngOnInit(): void {
    this.loadAuthors();
  }

  openDialog(author?: Author): void {
    const dialogRef = this.dialog.open(AuthorDialogComponent, {
      data: { author }
    });

    dialogRef.afterClosed().subscribe((result) => {
      if (!result) return;

      if (author) {
        this.authorService.update(author.id, result).subscribe(() => {
          this.snackBar.open('Autor atualizado', 'Ok', { duration: 2000 });
          this.loadAuthors();
        });
      } else {
        this.authorService.create(result).subscribe(() => {
          this.snackBar.open('Autor criado', 'Ok', { duration: 2000 });
          this.loadAuthors();
        });
      }
    });
  }

  onDelete(author: Author): void {
    if (!confirm(`Remover autor "${author.name}"?`)) return;

    this.authorService.delete(author.id).subscribe(() => {
      this.snackBar.open('Autor removido', 'Ok', { duration: 2000 });
      this.loadAuthors();
    });
  }

  private loadAuthors(): void {
    this.authorService.getAll().subscribe((authors) => this.store.setAuthors(authors));
  }
}
