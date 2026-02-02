import { Component, Inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatSelectModule } from '@angular/material/select';
import { Book } from '../../core/models/book';
import { Author } from '../../core/models/author';
import { Genre } from '../../core/models/genre';
import './dialog-layout.scss';

export interface BookDialogData {
  book?: Book;
  authors: Author[];
  genres: Genre[];
}

@Component({
  selector: 'app-book-dialog',
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatSelectModule
  ],
  template: `
    <h2 mat-dialog-title>{{ data.book ? 'Editar livro' : 'Novo livro' }}</h2>
    <form [formGroup]="form" (ngSubmit)="onSubmit()" mat-dialog-content class="dialog-grid">
      <mat-form-field appearance="outline" class="full-span">
        <mat-label>Titulo</mat-label>
        <input matInput formControlName="title" />
      </mat-form-field>

      <mat-form-field appearance="outline" class="full-span">
        <mat-label>Resumo</mat-label>
        <textarea matInput rows="3" formControlName="summary"></textarea>
      </mat-form-field>

      <mat-form-field appearance="outline">
        <mat-label>Data de publicacao</mat-label>
        <input matInput [matDatepicker]="picker" formControlName="publicationDate" />
        <mat-datepicker-toggle matIconSuffix [for]="picker"></mat-datepicker-toggle>
        <mat-datepicker #picker></mat-datepicker>
      </mat-form-field>

      <mat-form-field appearance="outline">
        <mat-label>Genero</mat-label>
        <mat-select formControlName="genreId">
          @for (genre of data.genres; track genre.id) {
            <mat-option [value]="genre.id">{{ genre.name }}</mat-option>
          }
        </mat-select>
      </mat-form-field>

      <mat-form-field appearance="outline">
        <mat-label>Autor</mat-label>
        <mat-select formControlName="authorId">
          @for (author of data.authors; track author.id) {
            <mat-option [value]="author.id">{{ author.name }}</mat-option>
          }
        </mat-select>
      </mat-form-field>
    </form>
    <mat-dialog-actions align="end">
      <button mat-button type="button" (click)="dialogRef.close()">Cancelar</button>
      <button mat-flat-button color="primary" type="submit" [disabled]="form.invalid" (click)="onSubmit()">
        Salvar
      </button>
    </mat-dialog-actions>
  `
})
export class BookDialogComponent {
  form;

  constructor(
    private formBuilder: FormBuilder,
    public dialogRef: MatDialogRef<BookDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: BookDialogData
  ) {
    this.form = this.formBuilder.group({
      title: ['', Validators.required],
      summary: [''],
      publicationDate: [null as Date | null],
      genreId: ['', Validators.required],
      authorId: ['', Validators.required]
    });

    if (data.book) {
      this.form.patchValue({
        title: data.book.title,
        summary: data.book.summary ?? '',
        publicationDate: data.book.publicationDate ? new Date(data.book.publicationDate) : null,
        genreId: data.book.genreId,
        authorId: data.book.authorId
      });
    }
  }

  onSubmit(): void {
    if (this.form.invalid) return;
    const value = this.form.getRawValue();
    const payload = {
      ...value,
      publicationDate: value.publicationDate
        ? value.publicationDate.toISOString().split('T')[0]
        : undefined
    };
    this.dialogRef.close(payload);
  }
}
