#nullable enable

namespace Anam
{
    public partial interface IKnowledgeClient
    {
        /// <summary>
        /// Upload knowledge group document<br/>
        /// Upload a document to a knowledge group (PDF, TXT, MD, DOCX, CSV up to 50MB).
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anam.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anam.KnowledgeDocument> UploadKnowledgeGroupDocumentAsync(
            string id,

            global::Anam.UploadKnowledgeGroupDocumentRequest request,
            global::Anam.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload knowledge group document<br/>
        /// Upload a document to a knowledge group (PDF, TXT, MD, DOCX, CSV up to 50MB).
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anam.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anam.AutoSDKHttpResponse<global::Anam.KnowledgeDocument>> UploadKnowledgeGroupDocumentAsResponseAsync(
            string id,

            global::Anam.UploadKnowledgeGroupDocumentRequest request,
            global::Anam.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload knowledge group document<br/>
        /// Upload a document to a knowledge group (PDF, TXT, MD, DOCX, CSV up to 50MB).
        /// </summary>
        /// <param name="id"></param>
        /// <param name="file">
        /// Document file (PDF, TXT, MD, DOCX, or CSV, max 50MB).
        /// </param>
        /// <param name="filename">
        /// Document file (PDF, TXT, MD, DOCX, or CSV, max 50MB).
        /// </param>
        /// <param name="chunkSize">
        /// Default Value: 1000
        /// </param>
        /// <param name="chunkOverlap">
        /// Default Value: 200
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Anam.KnowledgeDocument> UploadKnowledgeGroupDocumentAsync(
            string id,
            byte[] file,
            string filename,
            int? chunkSize = default,
            int? chunkOverlap = default,
            global::Anam.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Upload knowledge group document<br/>
        /// Upload a document to a knowledge group (PDF, TXT, MD, DOCX, CSV up to 50MB).
        /// </summary>
        /// <param name="id"></param>
        /// <param name="file">
        /// Document file (PDF, TXT, MD, DOCX, or CSV, max 50MB).
        /// </param>
        /// <param name="filename">
        /// Document file (PDF, TXT, MD, DOCX, or CSV, max 50MB).
        /// </param>
        /// <param name="chunkSize">
        /// Default Value: 1000
        /// </param>
        /// <param name="chunkOverlap">
        /// Default Value: 200
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anam.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anam.KnowledgeDocument> UploadKnowledgeGroupDocumentAsync(
            string id,
            global::System.IO.Stream file,
            string filename,
            int? chunkSize = default,
            int? chunkOverlap = default,
            global::Anam.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload knowledge group document<br/>
        /// Upload a document to a knowledge group (PDF, TXT, MD, DOCX, CSV up to 50MB).
        /// </summary>
        /// <param name="id"></param>
        /// <param name="file">
        /// Document file (PDF, TXT, MD, DOCX, or CSV, max 50MB).
        /// </param>
        /// <param name="filename">
        /// Document file (PDF, TXT, MD, DOCX, or CSV, max 50MB).
        /// </param>
        /// <param name="chunkSize">
        /// Default Value: 1000
        /// </param>
        /// <param name="chunkOverlap">
        /// Default Value: 200
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anam.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anam.AutoSDKHttpResponse<global::Anam.KnowledgeDocument>> UploadKnowledgeGroupDocumentAsResponseAsync(
            string id,
            global::System.IO.Stream file,
            string filename,
            int? chunkSize = default,
            int? chunkOverlap = default,
            global::Anam.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Upload knowledge group document<br/>
        /// Upload a document to a knowledge group (PDF, TXT, MD, DOCX, CSV up to 50MB).
        /// </summary>
        /// <param name="id"></param>
        /// <param name="file">
        /// The memory to send as the multipart 'file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filename">
        /// Document file (PDF, TXT, MD, DOCX, or CSV, max 50MB).
        /// </param>
        /// <param name="chunkSize">
        /// Default Value: 1000
        /// </param>
        /// <param name="chunkOverlap">
        /// Default Value: 200
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anam.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anam.KnowledgeDocument> UploadKnowledgeGroupDocumentAsync(
            string id,
            global::System.ReadOnlyMemory<byte> file,
            string filename,
            int? chunkSize = default,
            int? chunkOverlap = default,
            global::Anam.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload knowledge group document<br/>
        /// Upload a document to a knowledge group (PDF, TXT, MD, DOCX, CSV up to 50MB).
        /// </summary>
        /// <param name="id"></param>
        /// <param name="file">
        /// The sequence to send as the multipart 'file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filename">
        /// Document file (PDF, TXT, MD, DOCX, or CSV, max 50MB).
        /// </param>
        /// <param name="chunkSize">
        /// Default Value: 1000
        /// </param>
        /// <param name="chunkOverlap">
        /// Default Value: 200
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anam.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anam.KnowledgeDocument> UploadKnowledgeGroupDocumentAsync(
            string id,
            global::System.Buffers.ReadOnlySequence<byte> file,
            string filename,
            int? chunkSize = default,
            int? chunkOverlap = default,
            global::Anam.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}