using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;

public static class IPAddressUtil
{
    public static readonly IPAddress LocalHostAddress     = IPAddress.Parse("127.0.0.1");
    public static readonly IPAddress LocalLoopbackAddress = LocalHostAddress;

    public static IPAddress[] GetLocalAddresses()
    {
        var addresses = new List<IPAddress>();

        foreach (var networkInterface in NetworkInterface.GetAllNetworkInterfaces())
        {
            var status = networkInterface.OperationalStatus;

            if (status != OperationalStatus.Up && status != OperationalStatus.Unknown)
            {
                continue;
            }

            if (networkInterface.NetworkInterfaceType == NetworkInterfaceType.Loopback)
            {
                continue;
            }

            foreach (var unicastAddress in networkInterface.GetIPProperties().UnicastAddresses)
            {
                addresses.Add(unicastAddress.Address);
            }
        }

        return addresses.ToArray();
    }

    public static bool HasAddress(string address)
    {
        return !string.IsNullOrWhiteSpace(address)
            && IPAddress.TryParse(address.Trim(), out var parsedAddress)
            && HasAddress(parsedAddress);
    }

    public static bool HasAddress(IPAddress address)
    {
        if (address == null)
        {
            return false;
        }

        var bytes = GetComparableBytes(address);

        return GetLocalAddresses().Any(localAddress => GetComparableBytes(localAddress).SequenceEqual(bytes));
    }

    private static byte[] GetComparableBytes(IPAddress address)
    {
        return (address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address).GetAddressBytes();
    }
}