import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NotaFiscalService, NotaFiscal } from '../../services/nota-fiscal';
import { ProdutoService, Produto } from '../../services/produto';

@Component({
  selector: 'app-detalhe-nota',
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './detalhe-nota.html',
  styleUrl: './detalhe-nota.css',
})
export class DetalheNota implements OnInit {
  private route = inject(ActivatedRoute);
  private notaFiscalService = inject(NotaFiscalService);
  private produtoService = inject(ProdutoService);
  private fb = inject(FormBuilder);

  notaId!: number;
  nota = signal<NotaFiscal | null>(null);
  produtos = signal<Produto[]>([]);
  carregando = signal(true);
  erro = signal<string | null>(null);

  adicionandoItem = signal(false);
  erroItem = signal<string | null>(null);

  imprimindo = signal(false);
  erroImpressao = signal<string | null>(null);

  formItem = this.fb.group({
    produtoId: [null as number | null, Validators.required],
    quantidade: [1, [Validators.required, Validators.min(1)]],
  });

  ngOnInit(): void {
    this.notaId = Number(this.route.snapshot.paramMap.get('id'));
    this.carregarNota();
    this.carregarProdutos();
  }

  carregarNota(): void {
    this.notaFiscalService.obterPorId(this.notaId).subscribe({
      next: (dados) => {
        this.nota.set(dados);
        this.carregando.set(false);
      },
      error: () => {
        this.erro.set('Não foi possível carregar a nota fiscal.');
        this.carregando.set(false);
      }
    });
  }

  carregarProdutos(): void {
    this.produtoService.listar().subscribe({
      next: (dados) => this.produtos.set(dados),
      error: () => {}
    });
  }

  descricaoProduto(produtoId: number): string {
    const produto = this.produtos().find(p => p.id === produtoId);
    return produto ? produto.descricao : '';
  }

  adicionarItem(): void {
    if (this.formItem.invalid) {
      return;
    }

    const produtoId = this.formItem.value.produtoId!;
    const quantidade = this.formItem.value.quantidade!;
    const descricao = this.descricaoProduto(produtoId);

    this.adicionandoItem.set(true);
    this.erroItem.set(null);

    this.notaFiscalService.adicionarItem(this.notaId, {
      produtoId,
      descricaoProduto: descricao,
      quantidade
    }).subscribe({
      next: (notaAtualizada) => {
        this.nota.set(notaAtualizada);
        this.formItem.reset({ produtoId: null, quantidade: 1 });
        this.adicionandoItem.set(false);
      },
      error: (err) => {
        this.erroItem.set(err?.error?.erro ?? 'Não foi possível adicionar o item.');
        this.adicionandoItem.set(false);
      }
    });
  }

  imprimir(): void {
    this.imprimindo.set(true);
    this.erroImpressao.set(null);

    this.notaFiscalService.imprimir(this.notaId).subscribe({
      next: (notaAtualizada) => {
        this.nota.set(notaAtualizada);
        this.imprimindo.set(false);
      },
      error: (err) => {
        this.erroImpressao.set(err?.error?.erro ?? 'Não foi possível imprimir a nota.');
        this.imprimindo.set(false);
      }
    });
  }
}