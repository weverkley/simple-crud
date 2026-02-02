import { Component, Inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { Author } from '../../core/models/author';
import './dialog-layout.scss';

export interface AuthorDialogData {
  author?: Author;
}

@Component({
  selector: 'app-author-dialog',
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatDatepickerModule,
    MatNativeDateModule
  ],
  template: `
    <h2 mat-dialog-title>{{ data.author ? 'Editar autor' : 'Novo autor' }}</h2>
    <form [formGroup]="form" (ngSubmit)="onSubmit()" mat-dialog-content class="dialog-grid">
      <mat-form-field appearance="outline" class="full-span">
        <mat-label>Nome</mat-label>
        <input matInput formControlName="name" />
      </mat-form-field>

      <mat-form-field appearance="outline" class="full-span">
        <mat-label>Biografia</mat-label>
        <textarea matInput rows="3" formControlName="bio"></textarea>
      </mat-form-field>

      <mat-form-field appearance="outline">
        <mat-label>Data de nascimento</mat-label>
        <input matInput [matDatepicker]="picker" formControlName="birthDate" />
        <mat-datepicker-toggle matIconSuffix [for]="picker"></mat-datepicker-toggle>
        <mat-datepicker #picker></mat-datepicker>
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
export class AuthorDialogComponent {
  form;

  constructor(
    private formBuilder: FormBuilder,
    public dialogRef: MatDialogRef<AuthorDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: AuthorDialogData
  ) {
    this.form = this.formBuilder.group({
      name: ['', Validators.required],
      bio: [''],
      birthDate: [null as Date | null]
    });

    if (data.author) {
      this.form.patchValue({
        name: data.author.name,
        bio: data.author.bio ?? '',
        birthDate: data.author.birthDate ? new Date(data.author.birthDate) : null
      });
    }
  }

  onSubmit(): void {
    if (this.form.invalid) return;
    const value = this.form.getRawValue();
    const payload = {
      ...value,
      birthDate: value.birthDate ? value.birthDate.toISOString().split('T')[0] : undefined
    };
    this.dialogRef.close(payload);
  }
}
