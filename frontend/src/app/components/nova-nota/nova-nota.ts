import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { NotaFiscalService } from '../../services/nota-fiscal';

@Component({
  selector: 'app-nova-nota',
  imports: [CommonModule, RouterLink],
  templateUrl: './nova-nota.html',
  styleUrl: './nova-nota.css',
})
export class NovaNota {
  private notaFiscalService = inject(NotaFiscalService);
  private router = inject(Router);

  enviando = signal(false);
  erro = signal<string | null>(null);

  criar(): void {
    this.enviando.set(true);
    this.erro.set(null);

    this.notaFiscalService.criar().subscribe({
      next: (nota) => {
        this.router.navigate(['/notas', nota.id]);
      },
      error: (err) => {
        this.erro.set(err?.error?.erro ?? 'Não foi possível criar a nota fiscal.');
        this.enviando.set(false);
      }
    });
  }
}