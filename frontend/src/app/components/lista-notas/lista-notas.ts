import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { NotaFiscalService, NotaFiscal } from '../../services/nota-fiscal';

@Component({
  selector: 'app-lista-notas',
  imports: [CommonModule, RouterLink],
  templateUrl: './lista-notas.html',
  styleUrl: './lista-notas.css',
})
export class ListaNotas implements OnInit {
  private notaFiscalService = inject(NotaFiscalService);

  notas = signal<NotaFiscal[]>([]);
  carregando = signal(true);
  erro = signal<string | null>(null);

  ngOnInit(): void {
    this.notaFiscalService.listar().subscribe({
      next: (dados) => {
        this.notas.set(dados);
        this.carregando.set(false);
      },
      error: () => {
        this.erro.set('Não foi possível carregar as notas fiscais. Verifique se o serviço de Faturamento está no ar.');
        this.carregando.set(false);
      }
    });
  }
}