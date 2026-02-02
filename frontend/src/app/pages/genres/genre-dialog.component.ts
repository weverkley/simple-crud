import { Component, Inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { Genre } from '../../core/models/genre';
import './dialog-layout.scss';

export interface GenreDialogData {
  genre?: Genre;
}

@Component({
  selector: 'app-genre-dialog',
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule
  ],
  template: `
    <h2 mat-dialog-title>{{ data.genre ? 'Editar genero' : 'Novo genero' }}</h2>
    <form [formGroup]="form" (ngSubmit)="onSubmit()" mat-dialog-content class="dialog-grid">
      <mat-form-field appearance="outline" class="full-span">
        <mat-label>Nome</mat-label>
        <input matInput formControlName="name" />
      </mat-form-field>

      <mat-form-field appearance="outline" class="full-span">
        <mat-label>Descricao</mat-label>
        <textarea matInput rows="3" formControlName="description"></textarea>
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
export class GenreDialogComponent {
  form;

  constructor(
    private formBuilder: FormBuilder,
    public dialogRef: MatDialogRef<GenreDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: GenreDialogData
  ) {
    this.form = this.formBuilder.group({
      name: ['', Validators.required],
      description: ['']
    });

    if (data.genre) {
      this.form.patchValue({
        name: data.genre.name,
        description: data.genre.description ?? ''
      });
    }
  }

  onSubmit(): void {
    if (this.form.invalid) return;
    this.dialogRef.close(this.form.getRawValue());
  }
}
