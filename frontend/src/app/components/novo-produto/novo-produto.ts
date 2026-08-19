import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router , RouterLink } from '@angular/router';
import { ProdutoService } from '../../services/produto';

@Component({
  selector: 'app-novo-produto',
  imports: [CommonModule, ReactiveFormsModule ,RouterLink],
  templateUrl: './novo-produto.html',
  styleUrl: './novo-produto.css',
})
export class NovoProduto {
  private fb = inject(FormBuilder);
  private produtoService = inject(ProdutoService);
  private router = inject(Router);

  enviando = false;
  erro: string | null = null;

  form = this.fb.group({
    codigo: ['', Validators.required],
    descricao: ['', Validators.required],
    saldoInicial: [0, [Validators.required, Validators.min(0)]],
  });

  salvar(): void {
    if (this.form.invalid) {
      return;
    }

    this.enviando = true;
    this.erro = null;

    this.produtoService.criar(this.form.value as any).subscribe({
      next: () => {
        this.router.navigate(['/produtos']);
      },
      error: (err) => {
        this.erro = err?.error?.erro ?? 'Não foi possível cadastrar o produto.';
        this.enviando = false;
      }
    });
  }
}





