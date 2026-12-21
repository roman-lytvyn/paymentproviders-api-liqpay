using Newtonsoft.Json;

namespace PaymentProviders.Api.LiqPay.Models;

/// <summary>Travel details of a purchase, sent as <c>dae</c>.</summary>
public class LiqPayDetailAddenda
{
	/// <summary>Name of the airline.</summary>
	[JsonProperty("airLine")]
	public string? AirLine { get; set; }

	[JsonProperty("ticketNumber")]
	public string? TicketNumber { get; set; }

	[JsonProperty("passengerName")]
	public string? PassengerName { get; set; }

	[JsonProperty("flightNumber")]
	public string? FlightNumber { get; set; }

	[JsonProperty("originCity")]
	public string? OriginCity { get; set; }

	[JsonProperty("destCity")]
	public string? DestinationCity { get; set; }

	/// <summary>Date of the departure, such as <c>2026-03-01</c>.</summary>
	[JsonProperty("departureDate")]
	public string? DepartureDate { get; set; }
}
