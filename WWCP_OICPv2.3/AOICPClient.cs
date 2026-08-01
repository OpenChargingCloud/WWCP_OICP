/*
 * Copyright (c) 2014-2026 GraphDefined GmbH <achim.friedland@graphdefined.com>
 * This file is part of WWCP OICP <https://github.com/OpenChargingCloud/WWCP_OICP>
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

#region Usings

using System.Net.Security;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Runtime.CompilerServices;

using Newtonsoft.Json;

using org.GraphDefined.Vanaheimr.Illias;
using org.GraphDefined.Vanaheimr.Hermod;
using org.GraphDefined.Vanaheimr.Hermod.DNS;
using org.GraphDefined.Vanaheimr.Hermod.HTTP;

#endregion

namespace cloud.charging.open.protocols.OICPv2_3.CPO
{

    /// <summary>
    /// An abstract OICP client.
    /// </summary>
    public abstract class AOICPClient : AHTTPClient
    {

        #region Data

        /// <summary>
        /// The HTTP client.
        /// </summary>
        protected HTTPClient  newHTTPClient;

        /// <summary>
        /// A HTTP client pool for low-latency HTTP requests.
        /// </summary>
        protected HTTPClientPool  httpClientPool;

        #endregion

        #region Properties

        /// <summary>
        /// The JSON formatting to use.
        /// </summary>
        public Formatting  JSONFormatting    { get; set; } = Formatting.None;

        #endregion

        #region Constructor(s)

        public AOICPClient(URL                                                        RemoteURL,
                           HTTPHostname?                                              VirtualHostname              = null,
                           I18NString?                                                Description                  = null,
                           UInt16?                                                    MaxNumberOfPooledClients     = null,
                           IPVersionPreference?                                       PreferIPv4                   = null,

                           String?                                                    TLSHostname                  = null,
                           RemoteTLSServerCertificateValidationHandler<IHTTPClient>?  RemoteCertificateValidator   = null,
                           LocalCertificateSelectionHandler?                          LocalCertificateSelector     = null,
                           IEnumerable<X509Certificate2>?                             ClientCertificates           = null,
                           SslStreamCertificateContext?                               ClientCertificateContext     = null,
                           IEnumerable<X509Certificate2>?                             ClientCertificateChain       = null,
                           SslProtocols?                                              TLSProtocols                 = null,
                           HTTPContentType?                                           ContentType                  = null,
                           AcceptTypes?                                               Accept                       = null,
                           IHTTPAuthentication?                                       HTTPAuthentication           = null,
                           TOTPConfig?                                                TOTPConfig                   = null,

                           String?                                                    HTTPUserAgent                = null,
                           ConnectionType?                                            Connection                   = null,
                           TimeSpan?                                                  RequestTimeout               = null,
                           TransmissionRetryDelayDelegate?                            TransmissionRetryDelay       = null,
                           UInt16?                                                    MaxNumberOfRetries           = null,
                           UInt32?                                                    InternalBufferSize           = null,
                           Boolean?                                                   UseHTTPPipelining            = null,

                           Boolean?                                                   DisableLogging               = null,
                           IDNSClient?                                                DNSClient                    = null)

            : base(RemoteURL,
                   Description,
                   HTTPUserAgent,
                   HTTPAuthentication,

                   Accept,
                   ContentType,
                   Connection,
                   null, //DefaultRequestBuilder,

                   TLSHostname,
                   RemoteCertificateValidator,
                   LocalCertificateSelector,
                   ClientCertificates,
                   ClientCertificateContext,
                   ClientCertificateChain,
                   TLSProtocols,
                   null, //CipherSuitesPolicy,
                   null, //CertificateChainPolicy,
                   null, //CertificateRevocationCheckMode,
                   null, //ApplicationProtocols,
                   null, //AllowRenegotiation,
                   null, //AllowTLSResume,
                   TOTPConfig,

                   PreferIPv4,
                   null, //ConnectTimeout,
                   null, //ReceiveTimeout,
                   null, //SendTimeout,
                   TransmissionRetryDelay,
                   MaxNumberOfRetries,
                   null, //BufferSize,

                   null, //ConsumeRequestChunkedTEImmediately
                   null, //ConsumeResponseChunkedTEImmediately

                   DisableLogging,
                   DNSClient)

        {

            this.newHTTPClient   = new HTTPClient(

                                       URL:                              base.RemoteURL,
                                       Description:                      Description,

                                       HTTPUserAgent:                    HTTPUserAgent,
                                       DefaultRequestBuilder:            (httpClient) => new HTTPRequest.Builder(this, CancellationToken.None) {
                                                                                             Host         = this.RemoteURL.HostHeader,
                                                                                             Accept       = AcceptTypes.FromHTTPContentTypes(HTTPContentType.Application.JSON_UTF8),
                                                                                             ContentType  = HTTPContentType.Application.JSON_UTF8,
                                                                                             UserAgent    = httpClient.HTTPUserAgent,
                                                                                             Connection   = ConnectionType.KeepAlive
                                                                                         },

                                       RemoteCertificateValidator:       RemoteCertificateValidator is not null
                                                                             ? (sender,
                                                                                certificate,
                                                                                certificateChain,
                                                                                httpTestClient,
                                                                                policyErrors) => RemoteCertificateValidator.Invoke(
                                                                                                     sender,
                                                                                                     certificate,
                                                                                                     certificateChain,
                                                                                                     this,
                                                                                                     policyErrors
                                                                                                 )
                                                                             :  null,
                                       LocalCertificateSelector:         LocalCertificateSelector,
                                       ClientCertificates:               ClientCertificates,
                                       ClientCertificateContext:         ClientCertificateContext,
                                       ClientCertificateChain:           ClientCertificateChain,
                                       TLSProtocols:                     base.TLSProtocols,
                                       CertificateRevocationCheckMode:   X509RevocationMode.NoCheck,
                                       ApplicationProtocols:             null,
                                       AllowRenegotiation:               null,
                                       AllowTLSResume:                   null,

                                       IPVersionPreference:              IPVersionPreference,
                                       ConnectTimeout:                   null,
                                       ReceiveTimeout:                   null,
                                       SendTimeout:                      null,
                                       InternalBufferSize:               null,

                                       DNSClient:                        DNSClient

                                   );

            this.httpClientPool  = new HTTPClientPool(

                                       URL:                              base.RemoteURL,
                                       Description:                      Description,

                                       HTTPUserAgent:                    HTTPUserAgent,
                                       DefaultRequestBuilder:            (httpClient) => new HTTPRequest.Builder(this, CancellationToken.None) {
                                                                                             Host         = this.RemoteURL.HostHeader,
                                                                                             Accept       = AcceptTypes.FromHTTPContentTypes(HTTPContentType.Application.JSON_UTF8),
                                                                                             ContentType  = HTTPContentType.Application.JSON_UTF8,
                                                                                             UserAgent    = httpClient.HTTPUserAgent,
                                                                                             Connection   = ConnectionType.KeepAlive
                                                                                         },

                                       RemoteCertificateValidator:       RemoteCertificateValidator is not null
                                                                             ? (sender,
                                                                                certificate,
                                                                                certificateChain,
                                                                                httpTestClient,
                                                                                policyErrors) => RemoteCertificateValidator.Invoke(
                                                                                                     sender,
                                                                                                     certificate,
                                                                                                     certificateChain,
                                                                                                     this,
                                                                                                     policyErrors
                                                                                                 )
                                                                             :  null,
                                       LocalCertificateSelector:         LocalCertificateSelector,
                                       ClientCertificates:               ClientCertificates,
                                       ClientCertificateContext:         ClientCertificateContext,
                                       ClientCertificateChain:           ClientCertificateChain,
                                       TLSProtocols:                     base.TLSProtocols,
                                       CertificateRevocationCheckMode:   X509RevocationMode.NoCheck,
                                       ApplicationProtocols:             null,
                                       AllowRenegotiation:               null,
                                       AllowTLSResume:                   null,

                                       MaxNumberOfClients:               MaxNumberOfPooledClients ?? 6,

                                       IPVersionPreference:              IPVersionPreference,
                                       ConnectTimeout:                   null,
                                       ReceiveTimeout:                   null,
                                       SendTimeout:                      null,
                                       BufferSize:                       null,

                                       DNSClient:                        DNSClient

                                   );

        }

        #endregion


        #region (protected) LogEvent     (OICPIO, Logger, LogHandler, ...)

        protected async Task LogEvent<TDelegate>(String                                             OICPIO,
                                                 TDelegate?                                         Logger,
                                                 Func<TDelegate, Task>                              LogHandler,
                                                 [CallerArgumentExpression(nameof(Logger))] String  EventName     = "",
                                                 [CallerMemberName()]                       String  OICPCommand   = "")

            where TDelegate : Delegate

        {
            if (Logger is not null)
            {
                try
                {

                    await Task.WhenAll(
                              Logger.GetInvocationList().
                                     OfType<TDelegate>().
                                     Select(LogHandler)
                          );

                }
                catch (Exception e)
                {
                    await HandleErrors(OICPIO, $"{OICPCommand}.{EventName}", e);
                }
            }
        }

        #endregion

        #region (virtual)   HandleErrors (Module, Caller, ErrorResponse)

        public virtual Task HandleErrors(String  Module,
                                         String  Caller,
                                         String  ErrorResponse)
        {

            DebugX.Log($"{Module}.{Caller}: {ErrorResponse}");

            return Task.CompletedTask;

        }

        #endregion

        #region (virtual)   HandleErrors (Module, Caller, ExceptionOccurred)

        public virtual Task HandleErrors(String     Module,
                                         String     Caller,
                                         Exception  ExceptionOccurred)
        {

            DebugX.LogException(ExceptionOccurred, $"{Module}.{Caller}");

            return Task.CompletedTask;

        }

        #endregion


        #region Dispose()

        /// <summary>
        /// Dispose this object.
        /// </summary>
        public override void Dispose()
        {
            base.Dispose();
        }

        #endregion


    }

}
