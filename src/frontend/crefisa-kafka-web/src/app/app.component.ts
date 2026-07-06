import { CommonModule, CurrencyPipe, DatePipe } from '@angular/common';
import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';

interface LoanRequestForm {
  customerName: string;
  document: string;
  monthlyIncome: number;
  requestedAmount: number;
  installments: number;
}

interface LoanRequest {
  id: string;
  customerName: string;
  document: string;
  monthlyIncome: number;
  requestedAmount: number;
  installments: number;
  installmentValue: number;
  status: 'Received' | 'InAnalysis' | 'Approved' | 'Rejected';
  decisionReason: string | null;
  idempotencyKey: string;
  createdAt: string;
  decidedAt: string | null;
}

interface LoanRequestCreatedResult {
  loanRequest: LoanRequest;
  reusedFromIdempotency: boolean;
}

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule, CurrencyPipe, DatePipe],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent implements OnInit {
  private readonly apiUrl = 'http://localhost:5088/api/loan-requests';

  form: LoanRequestForm = {
    customerName: 'Ana Souza',
    document: '12345678901',
    monthlyIncome: 2500,
    requestedAmount: 8000,
    installments: 24
  };

  idempotencyKey = this.createIdempotencyKey();
  loans: LoanRequest[] = [];
  loading = false;
  submitting = false;
  message = 'Pronto para enviar uma solicitacao.';
  error = '';

  constructor(private readonly http: HttpClient) {
  }

  ngOnInit(): void {
    this.loadLoans();
  }

  submit(): void {
    this.submitting = true;
    this.error = '';
    this.message = 'API recebeu o pedido e vai gravar no SQL Server antes de publicar no Kafka.';

    const headers = new HttpHeaders({
      'Idempotency-Key': this.idempotencyKey
    });

    this.http.post<LoanRequestCreatedResult>(this.apiUrl, this.form, { headers }).subscribe({
      next: (result) => {
        this.submitting = false;
        this.message = result.reusedFromIdempotency
          ? 'Mesma chave detectada: a API devolveu a resposta salva e nao criou outro pedido.'
          : 'Pedido criado. O outbox vai publicar no Kafka e o Worker vai atualizar o status.';
        this.loadLoans();
      },
      error: (response: unknown) => {
        this.submitting = false;
        this.error = this.describeError(response);
      }
    });
  }

  loadLoans(): void {
    this.loading = true;
    this.http.get<LoanRequest[]>(`${this.apiUrl}?take=20`).subscribe({
      next: (loans) => {
        this.loading = false;
        this.loans = loans;
      },
      error: (response: unknown) => {
        this.loading = false;
        this.error = this.describeError(response);
      }
    });
  }

  generateNewKey(): void {
    this.idempotencyKey = this.createIdempotencyKey();
    this.message = 'Nova chave criada. Agora o proximo envio pode virar uma nova solicitacao.';
    this.error = '';
  }

  trackById(_: number, loan: LoanRequest): string {
    return loan.id;
  }

  statusText(status: LoanRequest['status']): string {
    const labels: Record<LoanRequest['status'], string> = {
      Received: 'Recebida',
      InAnalysis: 'Em analise',
      Approved: 'Aprovada',
      Rejected: 'Reprovada'
    };

    return labels[status];
  }

  statusClass(status: LoanRequest['status']): string {
    return status.toLowerCase();
  }

  private createIdempotencyKey(): string {
    return crypto.randomUUID();
  }

  private describeError(response: unknown): string {
    if (response instanceof HttpErrorResponse) {
      const detail = response.error?.detail ?? response.message;
      return `Erro ${response.status}: ${detail}`;
    }

    return 'Erro inesperado ao conversar com a API.';
  }
}
